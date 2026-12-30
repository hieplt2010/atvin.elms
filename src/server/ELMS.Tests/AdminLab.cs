using System.Data.Common;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Elms.Domain;
using Elms.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Elms.Tests;

public sealed record Reply(int Status, string? Code, JsonElement Body, string Raw, string? Location)
{
    public string Id => Body.GetProperty("id").GetString()!;
    public Guid Version => Body.GetProperty("version").GetGuid();
}

// Dựng API thật trên SQLite riêng có tài khoản quản trị thử, kèm hàm tạo dữ liệu và đối chiếu DB.
public sealed class AdminLab : IAsyncDisposable
{
    public static string Secret() => "Zz2!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24));

    public TransactionGate Gate { get; } = new();
    public SqlProbe Sql { get; } = new(new HttpContextAccessor());
    public PasswordProbe Passwords { get; } = new();
    public ApiFactory App { get; }
    public Trial Trial { get; }
    public Guid A { get; private set; }
    public Guid B { get; private set; }

    private AdminLab(Trial trial)
    {
        Trial = trial;
        App = new(trial, probe: Passwords, admin: true, configure: services => services
            .ConfigureDbContext<ElmsDb>(o => o.AddInterceptors(Gate, Sql)));
    }

    public static async Task<AdminLab> Start(Trial trial)
    {
        var lab = new AdminLab(trial);
        await lab.App.WithDatabase(async db =>
        {
            lab.A = (await db.Branches.SingleAsync(b => b.Code == "DEMO-A")).Id;
            lab.B = (await db.Branches.SingleAsync(b => b.Code == "DEMO-B")).Id;
        });
        return lab;
    }

    public ValueTask DisposeAsync() => App.DisposeAsync();
    public HttpClient Guest() => App.CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/") });

    public static async Task<Reply> Send(HttpClient client, string method, string path, object? body = null, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (body is not null) request.Content = body as HttpContent ?? JsonContent.Create(body);
        using var response = await client.SendAsync(request, ct);
        var raw = await response.Content.ReadAsStringAsync(ct);
        var json = raw.Length > 0 ? JsonDocument.Parse(raw).RootElement.Clone() : default;
        Assert.True(response.Headers.CacheControl?.NoStore);
        if ((int)response.StatusCode < 400) return new((int)response.StatusCode, null, json, raw, response.Headers.Location?.ToString());
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.False(string.IsNullOrEmpty(json.GetProperty("traceId").GetString()));
        return new((int)response.StatusCode, json.GetProperty("code").GetString(), json, raw, null);
    }

    public static async Task<Reply> Ok(HttpClient client, string method, string path, object? body = null, int status = 200)
    {
        var reply = await Send(client, method, path, body);
        Assert.True(status == reply.Status, $"{method} {path}: {reply.Status} {reply.Code}");
        if (status == 204) Assert.Empty(reply.Raw);
        return reply;
    }

    public static async Task<Reply> Fail(HttpClient client, string method, string path, object? body, int status, string code)
    {
        var reply = await Send(client, method, path, body);
        Assert.True((status, code) == (reply.Status, reply.Code), $"{method} {path}: cần {status} {code}, nhận {reply.Status} {reply.Code}");
        return reply;
    }

    // Lệnh bị từ chối không đổi dữ liệu nào và để lại đúng một dòng nhật ký.
    public async Task Deny(string label, HttpClient client, string method, string path, object? body, int status, string code)
    {
        string before = await Snapshot();
        long last = await LastAudit();
        var reply = await Send(client, method, path, body);
        Assert.True((status, code) == (reply.Status, reply.Code), $"{label}: cần {status} {code}, nhận {reply.Status} {reply.Code}");
        Assert.True(before == await Snapshot(), label + ": dữ liệu đã thay đổi");
        await DeniedOnce(last, method, path, status, code, label);
    }

    public async Task DeniedOnce(long after, string method, string path, int status, string code, string label = "")
    {
        var row = Assert.Single(await Audits(after));
        string action = (method, path.Split('/')) switch
        {
            ("POST", ["users"]) => "user.create.denied",
            ("POST", ["roles"]) => "role.create.denied",
            ("PUT", ["roles", _]) => "role.update.denied",
            ("PUT", ["roles", _, "permissions"]) => "permission.update.denied",
            ("PUT", ["users", _, "roles"]) => "grant.update.denied",
            ("POST", ["branches", _, "rename"]) => "branch.update.denied",
            _ => "AccessDenied"
        };
        Assert.True((action, status) == (row.Action, row.Status), $"{label}: {row.Action} {row.Status}");
        Assert.Null(row.ChangesJson);
        Assert.Null(row.BranchId);
        Assert.Equal(row.ResourceId?.ToString(), row.ResourceKey);
        if (action != "AccessDenied") Assert.Equal(code, row.Summary);
    }

    public async Task<T> Read<T>(Func<ElmsDb, Task<T>> read)
    {
        T value = default!;
        await App.WithDatabase(async db => value = await read(db));
        return value;
    }

    public Task<long> LastAudit() => Read(db => db.AuditLogs.MaxAsync(e => (long?)e.Id).ContinueWith(t => t.Result ?? 0));
    public Task<List<AuditEntry>> Audits(long after) => Read(db => db.AuditLogs.Where(e => e.Id > after).OrderBy(e => e.Id).ToListAsync());
    public Task<string> UserId(string name) => Read(db => db.Users.Where(u => u.UserName == name).Select(u => u.Id).SingleAsync());
    public Task<string> RoleId(string code) => Read(db => db.Roles.Where(r => r.Name == code).Select(r => r.Id).SingleAsync());
    public Task<Guid> GrantsVersion(string id) => Read(db => db.Users.Where(u => u.Id == id).Select(u => u.GrantsVersion).SingleAsync());
    public Task<Guid> RoleVersion(string id) =>
        Read(db => db.Roles.Where(r => r.Id == id).Select(r => EF.Property<Guid>(r, "Version")).SingleAsync());

    // Mọi bảng trừ nhật ký.
    public Task<string> Snapshot() => Read(async db =>
    {
        var text = new StringBuilder();
        await db.Database.OpenConnectionAsync();
        var tables = new List<string>();
        using (var names = db.Database.GetDbConnection().CreateCommand())
        {
            names.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT IN ('AuditLogs','sqlite_sequence') ORDER BY name";
            using var reader = await names.ExecuteReaderAsync();
            while (await reader.ReadAsync()) tables.Add(reader.GetString(0));
        }
        foreach (var table in tables)
        {
            using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = $"SELECT * FROM \"{table}\" ORDER BY 1, 2";
            using var reader = await command.ExecuteReaderAsync();
            var values = new object[reader.FieldCount];
            while (await reader.ReadAsync()) { reader.GetValues(values); text.Append(table).Append('|').AppendJoin('|', values).Append('\n'); }
        }
        return text.ToString();
    });

    public async Task<string> Role(string code, string[]? keys = null, string[]? delegable = null)
    {
        var role = new Role { Name = code, NormalizedName = code.ToUpperInvariant(), DisplayName = code };
        await App.WithDatabase(async db =>
        {
            db.Roles.Add(role);
            db.RoleClaims.AddRange((keys ?? []).Select(k => new IdentityRoleClaim<string> { RoleId = role.Id, ClaimType = "permission", ClaimValue = k }));
            db.DelegablePermissions.AddRange((delegable ?? []).Select(k => new DelegablePermission { RoleId = role.Id, PermissionKey = k }));
            await db.SaveChangesAsync();
        });
        return role.Id;
    }

    public async Task<string> User(string name, Guid? branch, params (string Role, Scope Scope, Guid[] Branches)[] grants)
    {
        using var scope = App.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();
        var db = scope.ServiceProvider.GetRequiredService<ElmsDb>();
        var account = new Account { UserName = "demo." + name, Working = true, ManagementBranchId = branch };
        Assert.True((await users.CreateAsync(account, Trial.Password)).Succeeded);
        foreach (var (role, kind, branches) in grants)
        {
            db.UserRoles.Add(new IdentityUserRole<string> { UserId = account.Id, RoleId = role });
            if (kind != Scope.None) db.MembershipScopes.Add(new MembershipScope { UserId = account.Id, RoleId = role, Scope = kind });
            db.Assignments.AddRange(branches.Select(b => new Assignment { UserId = account.Id, RoleId = role, BranchId = b }));
        }
        await db.SaveChangesAsync();
        return account.Id;
    }

    public static object Grant(string role, string scope, params Guid[] branches) => new { roleId = role, scope, branchIds = branches };

    public async Task<object> Grants(string user, params object[] grants) => new { version = await GrantsVersion(user), grants };
}

// Chạy trọn một lệnh khác ngay trước khi lệnh thứ nhất mở giao dịch. Chỉ kích hoạt một lần.
public sealed class TransactionGate : DbTransactionInterceptor
{
    private Func<Task>? next;
    public bool Fired { get; private set; }
    public void Once(Func<Task> action) => (next, Fired) = (action, false);

    public override async ValueTask<InterceptionResult<DbTransaction>> TransactionStartingAsync(DbConnection connection,
        TransactionStartingEventData eventData, InterceptionResult<DbTransaction> result, CancellationToken cancellationToken = default)
    {
        if (Interlocked.Exchange(ref next, null) is { } action)
        {
            await Task.Run(action, CancellationToken.None);
            Fired = true;
        }
        return result;
    }
}
