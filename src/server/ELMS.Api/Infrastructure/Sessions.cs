using System.Security.Claims;
using Elms.Domain;
using Elms.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Elms.Infrastructure;

public sealed class Sessions(ElmsDb db, UserManager<Account> users, IAudit audit, SymmetricSecurityKey key) : ISessions
{
    public const string Issuer = "elms-api";
    public const string Audience = "elms-web";
    // Một tiến trình, tối đa 30 lượt/phút/nguồn. Khóa ngắn theo nhóm tên để tránh mất lượt sai đồng thời.
    private static readonly SemaphoreSlim[] Gates = Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1)).ToArray();
    private static readonly Account Dummy = new();
    private static readonly string DummyHash = new PasswordHasher<Account>().HashPassword(Dummy, Guid.NewGuid().ToString());

    public async Task<(LoginResult? Result, string? UserId)> Login(Credentials input, string traceId, CancellationToken ct)
    {
        var name = input.UserName!.Trim();
        var gate = Gates[(uint)users.NormalizeName(name)!.GetHashCode() % Gates.Length];
        await gate.WaitAsync(ct);
        try
        {
            var user = await users.FindByNameAsync(name);
            if (user is null || !user.Working || await users.IsLockedOutAsync(user))
            {
                users.PasswordHasher.VerifyHashedPassword(Dummy, DummyHash, input.Password!);
                return (null, user?.Id);
            }
            if (!await users.CheckPasswordAsync(user, input.Password!))
            {
                await users.AccessFailedAsync(user);
                return (null, user.Id);
            }
            if (!(await users.ResetAccessFailedCountAsync(user)).Succeeded) return (null, user.Id);
            // Việc kiểm tra mật khẩu diễn ra trước giao dịch. Một lệnh đổi mật khẩu có thể vừa hoàn tất.
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            var latest = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == user.Id, ct);
            if (latest is null || !latest.Working || latest.SecurityStamp != user.SecurityStamp
                || await users.IsLockedOutAsync(latest)) return (null, user.Id);
            var now = DateTime.UtcNow;
            var expires = new DateTime(now.AddMinutes(15).Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond,
                DateTimeKind.Utc);
            var session = new Session { UserId = user.Id, ExpiresAtUtc = expires };
            var jwt = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = Issuer, Audience = Audience, IssuedAt = now, NotBefore = now, Expires = expires,
                Subject = new ClaimsIdentity([new Claim("sub", user.Id), new Claim("sid", session.Id.ToString())]),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            });
            db.Sessions.Add(session);
            await audit.Save("Login", 200, traceId, user.Id, "Account", ct);
            await tx.CommitAsync(ct);
            return (new LoginResult(jwt, expires), user.Id);
        }
        finally { gate.Release(); }
    }

    public async Task<PasswordOutcome> ChangePassword(string userId, string sessionId, string current, string next,
        string traceId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        if (!await IsActive(userId, sessionId, ct)) return PasswordOutcome.InvalidSession;
        var user = await db.Users.SingleAsync(u => u.Id == userId, ct);
        // Identity dùng ConcurrencyStamp và đổi SecurityStamp khi lưu mật khẩu mới.
        var result = await users.ChangePasswordAsync(user, current, next);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure)))
                return PasswordOutcome.Conflict;
            return result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
                ? PasswordOutcome.Invalid : PasswordOutcome.Policy;
        }
        var now = DateTime.UtcNow;
        await db.Sessions.Where(s => s.UserId == userId && s.RevokedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.RevokedAtUtc, now)
                .SetProperty(s => EF.Property<DateTime>(s, "UpdatedAtUtc"), now)
                .SetProperty(s => EF.Property<string>(s, "UpdatedBy"), userId)
                .SetProperty(s => EF.Property<Guid>(s, "Version"), Guid.NewGuid()), ct);
        await audit.Save("auth.password.changed", 204, traceId, userId, "Account", ct);
        await tx.CommitAsync(ct);
        return PasswordOutcome.Changed;
    }

    public async Task<bool> IsActive(string? userId, string? sessionId, CancellationToken ct)
    {
        if (userId is null || !Guid.TryParse(sessionId, out Guid id)) return false;
        var now = DateTime.UtcNow;
        var account = await (from s in db.Sessions
                             join u in db.Users on s.UserId equals u.Id
                             where s.Id == id && s.UserId == userId && !s.RevokedAtUtc.HasValue
                                && s.ExpiresAtUtc > now && u.Working
                             select u).AsNoTracking().SingleOrDefaultAsync(ct);
        return account is not null && !await users.IsLockedOutAsync(account);
    }

    public async Task<bool> Logout(string userId, Guid sessionId, string traceId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var count = await db.Sessions.Where(s => s.Id == sessionId && s.UserId == userId
            && s.RevokedAtUtc == null && s.ExpiresAtUtc > now)
            .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.RevokedAtUtc, now)
                .SetProperty(s => EF.Property<DateTime>(s, "UpdatedAtUtc"), now)
                .SetProperty(s => EF.Property<string>(s, "UpdatedBy"), userId)
                .SetProperty(s => EF.Property<Guid>(s, "Version"), Guid.NewGuid()), ct);
        if (count != 1) return false;
        await audit.Save("Logout", 204, traceId, userId, "Account", ct);
        await tx.CommitAsync(ct);
        return true;
    }
}
