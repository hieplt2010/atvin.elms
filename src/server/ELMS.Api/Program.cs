using System.Net;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Elms.Application;
using Elms.Domain;
using Elms.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
string Required(string name) => builder.Configuration[name] is { Length: > 0 } value
    && !string.IsNullOrWhiteSpace(value) ? value : throw new InvalidOperationException(name);
var dbPath = Required("ELMS_DB_PATH");
bool Enabled(string name) => (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Demo"))
    && string.Equals(builder.Configuration[name], "true", StringComparison.OrdinalIgnoreCase);
var seedPassword = Enabled("ELMS_SEED_DEMO") ? Required("ELMS_DEMO_PASSWORD") : null;
bool seedAdmin = Enabled("ELMS_SEED_ADMIN_DEMO");
if (seedAdmin && seedPassword is null) throw new InvalidOperationException("ELMS_SEED_ADMIN_DEMO cần ELMS_SEED_DEMO=true");
byte[] bytes;
try { bytes = Convert.FromBase64String(Required("ELMS_JWT_KEY")); }
catch (FormatException) { throw new InvalidOperationException("ELMS_JWT_KEY"); }
if (bytes.Length < 32) throw new InvalidOperationException("ELMS_JWT_KEY");
var key = new SymmetricSecurityKey(bytes);
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.AspNetCore.Identity", LogLevel.None);
builder.Logging.AddFilter("Microsoft.IdentityModel", LogLevel.None);
builder.Logging.AddFilter("Microsoft.AspNetCore.Authentication", LogLevel.None);
var services = builder.Services;
services.AddSingleton(key);
services.AddDbContext<ElmsDb>(options =>
{
    var connection = new SqliteConnection(Database.Connection(dbPath));
    connection.CreateFunction<string, string>("lower", text => text.ToLowerInvariant(), isDeterministic: true);
    options.UseSqlite(connection, contextOwnsConnection: true);
});
services.AddIdentityCore<Account>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
}).AddRoles<Role>().AddEntityFrameworkStores<ElmsDb>();
services.AddScoped<ISessions, Sessions>();
services.AddScoped<ChangePassword>();
services.AddScoped<IAudit, Audit>();
services.AddScoped<IBranchReader, BranchReader>();
services.AddScoped<Branches>();
services.AddScoped<IAdministration, AdministrationStore>();
services.AddScoped<Administration>();
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.IncludeErrorDetails = false;
    o.SaveToken = false;
    o.TokenValidationParameters = new()
    {
        ValidateIssuerSigningKey = true, IssuerSigningKey = key,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidateIssuer = true, ValidIssuer = Sessions.Issuer,
        ValidateAudience = true, ValidAudience = Sessions.Audience,
        ValidateLifetime = true, RequireExpirationTime = true, ClockSkew = TimeSpan.Zero
    };
    o.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var sessions = ctx.HttpContext.RequestServices.GetRequiredService<ISessions>();
            if (!await sessions.IsActive(ctx.Principal?.FindFirstValue("sub"),
                ctx.Principal?.FindFirstValue("sid"), CancellationToken.None))
                ctx.Fail("Phiên không hợp lệ.");
        }
    };
});
services.AddAuthorization();
services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    o.AddPolicy("change-password", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.User.FindFirstValue("sub")!,
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(5), QueueLimit = 0 }));
    o.AddPolicy("admin-write", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.User.FindFirstValue("sub")!,
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
services.AddOpenApi();
services.ConfigureHttpJsonOptions(o => o.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow);
services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = false);
builder.WebHost.ConfigureKestrel(o => { o.AddServerHeader = false; o.Limits.MaxRequestBodySize = 16384; });

var app = builder.Build();
await Database.InitializeAsync(app.Services, seedPassword, seedAdmin);
app.Use(async (ctx, next) =>
{
    var headers = ctx.Response.Headers;
    headers.CacheControl = "no-store";
    headers.XContentTypeOptions = "nosniff";
    headers.XFrameOptions = "DENY";
    headers.ContentSecurityPolicy = "default-src 'none'";
    try { await next(); }
    catch (Exception ex) when (!ctx.Response.HasStarted
        && (AuditedCommand.Find(ctx.Request) is not null || !ctx.RequestAborted.IsCancellationRequested))
    {
        app.Logger.LogError("Lỗi {Kind} tại {Trace}", ex.GetType().Name, ctx.TraceIdentifier);
        if (AuditedCommand.Find(ctx.Request) is { } command && !ctx.Items.ContainsKey("denialSaved"))
        {
            try { await AuditDenial(ctx, command, 500, "server_error"); }
            catch (Exception) { app.Logger.LogError("Không ghi được nhật ký từ chối tại {Trace}", ctx.TraceIdentifier); }
        }
        if (ctx.RequestAborted.IsCancellationRequested) return;
        await Results.Problem(statusCode: 500, extensions: new Dictionary<string, object?> {
            ["traceId"] = ctx.TraceIdentifier, ["code"] = "server_error" }).ExecuteAsync(ctx);
    }
});
app.UseStatusCodePages(async context =>
{
    var ctx = context.HttpContext;
    var status = ctx.Response.StatusCode;
    var endpoint = ctx.GetEndpoint()?.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName;
    bool login = endpoint == "Login";
    var (code, detail) = ctx.Items["passwordOutcome"] switch
    {
        PasswordOutcome.Required => ("password_required", "Nhập đầy đủ ba trường mật khẩu."),
        PasswordOutcome.TooLong => ("password_too_long", "Mỗi trường mật khẩu tối đa 1024 ký tự."),
        PasswordOutcome.Mismatch => ("password_mismatch", "Mật khẩu xác nhận chưa khớp."),
        PasswordOutcome.Unchanged => ("password_unchanged", "Mật khẩu mới phải khác mật khẩu hiện tại."),
        PasswordOutcome.Invalid => ("password_invalid", "Mật khẩu hiện tại không đúng."),
        PasswordOutcome.Policy => ("password_policy", "Dùng ít nhất 6 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt."),
        PasswordOutcome.Conflict => ("password_conflict", "Tài khoản đã thay đổi. Vui lòng đăng nhập lại."),
        _ => Describe(ctx.Items["errorCode"] as string ?? status switch
        {
            401 => "session_invalid",
            403 => "forbidden",
            404 => "not_found",
            429 => "too_many_attempts",
            _ => "invalid_request"
        })
    };
    static (string, string?) Describe(string code) => (code, AdminEndpoints.Detail(code));
    if (AuditedCommand.Find(ctx.Request) is { } command) await AuditDenial(ctx, command, status, code);
    else if (login || status is 401 or 403 or 404)
    {
        var actor = ctx.User.FindFirstValue("sub");
        var audit = ctx.RequestServices.GetRequiredService<IAudit>();
        using var limit = AuditLimit();
        await audit.Save(login ? "Login" : "AccessDenied", status, ctx.TraceIdentifier,
            login ? ctx.Items["loginActor"] as string : actor, endpoint ?? "API", limit.Token,
            Guid.TryParse(ctx.Request.RouteValues["id"] as string, out var id) ? id : null);
    }
    await Results.Problem(statusCode: status, detail: detail,
        extensions: new Dictionary<string, object?> { ["traceId"] = ctx.TraceIdentifier, ["code"] = code }).ExecuteAsync(ctx);
});
app.Use(async (ctx, next) =>
{
    if (!ctx.Request.IsHttps && !(app.Environment.IsDevelopment()
        && ctx.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip)))
    {
        ctx.Response.StatusCode = 400;
        return;
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

var api = app.MapGroup("/api/v1");
api.MapPost("/auth/login", async (Credentials body, HttpContext ctx, ISessions sessions) =>
{
    if (!body.Valid) return Results.BadRequest();
    // Không hủy theo kết nối. Identity đã tính lượt thử thì phải có kết quả và nhật ký.
    var login = await sessions.Login(body, ctx.TraceIdentifier, CancellationToken.None);
    ctx.Items["loginActor"] = login.UserId;
    return login.Result is null ? Results.Unauthorized() : Results.Ok(login.Result);
}).WithName("Login").RequireRateLimiting("login").Produces<LoginResult>().ProducesProblem(400)
    .ProducesProblem(401).ProducesProblem(429);

var secured = api.MapGroup("").RequireAuthorization();
secured.MapPost("/auth/change-password", async (PasswordInput body, HttpContext ctx, ChangePassword command) =>
{
    if (ctx.Request.Query.Count != 0) return Results.BadRequest();
    var outcome = await command.Execute(body, ctx.User.FindFirstValue("sub")!, ctx.User.FindFirstValue("sid")!,
        ctx.TraceIdentifier, CancellationToken.None);
    ctx.Items["passwordOutcome"] = outcome;
    return Results.StatusCode(outcome switch
    {
        PasswordOutcome.Changed => 204,
        PasswordOutcome.InvalidSession => 401,
        PasswordOutcome.Conflict => 409,
        _ => 400
    });
}).WithName("ChangePassword").RequireRateLimiting("change-password")
    .Produces(204).ProducesProblem(400).ProducesProblem(401).ProducesProblem(409).ProducesProblem(429);
secured.MapGet("/users/me", async (ClaimsPrincipal user, Branches reader, CancellationToken ct) =>
    await reader.Me(user.FindFirstValue("sub")!, ct)).WithName("Profile").ProducesProblem(401);
secured.MapGet("/branches", async (ClaimsPrincipal user, Branches reader, HttpContext ctx, CancellationToken ct,
    int page = 1, int pageSize = 20, string sort = "code", string? search = null, string? code = null) =>
{
    var query = new BranchQuery(page, pageSize, sort, search, code);
    if (!query.Valid || ctx.Request.Query.Any(p => p.Value.Count != 1 ||
        p.Key is not ("page" or "pageSize" or "sort" or "search" or "code"))) return Results.BadRequest();
    var result = await reader.List(user.FindFirstValue("sub")!, query, ct);
    return result is null ? Results.Forbid() : Results.Ok(result);
}).WithName("Branches").Produces<BranchPage>().ProducesProblem(400).ProducesProblem(401).ProducesProblem(403);
secured.MapGet("/branches/{id}", async (string id, ClaimsPrincipal user, Branches reader) =>
{
    var result = await reader.Detail(user.FindFirstValue("sub")!, Guid.TryParse(id, out var key) ? key : Guid.Empty);
    if (!result.Allowed) return Results.Forbid();
    return result.Item is null ? Results.NotFound() : Results.Ok(result.Item);
}).WithName("Branch").Produces<BranchItem>().ProducesProblem(401).ProducesProblem(403).ProducesProblem(404);
secured.MapPost("/auth/logout", async (HttpContext ctx, ISessions sessions) =>
    await sessions.Logout(ctx.User.FindFirstValue("sub")!, Guid.Parse(ctx.User.FindFirstValue("sid")!),
        ctx.TraceIdentifier, CancellationToken.None) ? Results.NoContent() : Results.Unauthorized())
    .WithName("Logout").Produces(204).ProducesProblem(401);
secured.MapAdministration();

await app.RunAsync();
// Nhật ký từ chối phải ghi được cả khi trình duyệt đã ngắt kết nối, nên chỉ giới hạn theo thời gian.
static CancellationTokenSource AuditLimit() => new(TimeSpan.FromSeconds(5));

static async Task AuditDenial(HttpContext ctx, AuditedCommand command, int status, string code)
{
    // Tách ngữ cảnh để không ghi lại thay đổi đã hoàn tác từ giao dịch của lệnh.
    await using var scope = ctx.RequestServices.CreateAsyncScope();
    using var limit = AuditLimit();
    await scope.ServiceProvider.GetRequiredService<IAudit>().Save(command.Action, status,
        ctx.TraceIdentifier, ctx.User.FindFirstValue("sub"), command.Resource, limit.Token, command.Id,
        command.IsPassword ? null : new AuditDetail(null, code, null));
    ctx.Items["denialSaved"] = true;
}
public partial class Program;

