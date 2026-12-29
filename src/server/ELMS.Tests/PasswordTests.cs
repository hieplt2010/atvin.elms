using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Elms.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Elms.Tests;

public sealed class PasswordTests : IDisposable
{
    private const string Path = "auth/change-password";
    private readonly Trial trial = new();
    private static string NewSecret() => "Zz2!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    public void Dispose() => trial.Dispose();

    private static HttpClient Guest(ApiFactory app) =>
        app.CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/") });

    private static Task<HttpResponseMessage> Login(HttpClient client, string password) =>
        client.PostAsJsonAsync("auth/login", new { userName = "demo.customer", password });

    private Task<HttpResponseMessage> Change(HttpClient client, string next) =>
        client.PostAsJsonAsync(Path, new PasswordInput(trial.Password, next, next));

    private static async Task Error(HttpResponseMessage response, int status, string code)
    {
        Assert.Equal(status, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task TwoSessionsRevokedAndExact1024CharactersSurviveRestart()
    {
        string next = " " + NewSecret().PadRight(1022, 'x') + " ";
        await using (var app = new ApiFactory(trial))
        {
            using var first = await app.SignIn("customer");
            using var second = await app.SignIn("customer");
            using var other = await app.SignIn("a");
            await Error(await Change(first, next + "x"), 400, "password_too_long");
            var changed = await Change(first, next);
            Assert.Equal(204, (int)changed.StatusCode);
            Assert.True(changed.Headers.CacheControl?.NoStore);
            Assert.Empty(await changed.Content.ReadAsByteArrayAsync());
            await Error(await first.GetAsync("users/me"), 401, "session_invalid");
            await Error(await second.GetAsync("users/me"), 401, "session_invalid");
            await Error(await Change(second, NewSecret()), 401, "session_invalid");
            Assert.True((await other.GetAsync("users/me")).IsSuccessStatusCode);
            await app.WithDatabase(async db =>
            {
                var id = (await db.Users.SingleAsync(u => u.UserName == "demo.customer")).Id;
                Assert.Equal(2, await db.Sessions.CountAsync(s => s.UserId == id && s.RevokedAtUtc != null));
                var rows = await db.AuditLogs.ToListAsync();
                Assert.Single(rows, e => e.Action == "auth.password.changed" && e.Status == 204 && e.UserId == id);
                var history = JsonSerializer.Serialize(rows);
                Assert.True(!history.Contains(next.Trim()) && !history.Contains(trial.Password));
            });
        }
        await using var restarted = new ApiFactory(trial);
        using var guest = Guest(restarted);
        await Error(await Login(guest, trial.Password), 401, "session_invalid");
        await Error(await Login(guest, next.Trim()), 401, "session_invalid");
        Assert.Equal(200, (int)(await Login(guest, next)).StatusCode);
    }

    [Fact]
    public async Task InvalidRequestsNeverRevokeAndShareRateLimitAcrossSessions()
    {
        await using var app = new ApiFactory(trial);
        using var guest = Guest(app);
        using var first = await app.SignIn("customer");
        using var second = await app.SignIn("customer");
        using var other = await app.SignIn("a");
        string next = NewSecret();
        await Error(await Change(guest, next), 401, "session_invalid");
        await Error(await first.PostAsJsonAsync(Path, new PasswordInput(NewSecret(), next, next)), 400, "password_invalid");
        await Error(await Change(first, next[..2]), 400, "password_policy");
        await Error(await Change(second, trial.Password), 400, "password_unchanged");
        await Error(await second.PostAsJsonAsync(Path, new PasswordInput(trial.Password, next, next + " ")), 400, "password_mismatch");
        await Error(await first.PostAsJsonAsync(Path, new PasswordInput(" ", next, next)), 400, "password_required");
        await Error(await Change(second, next), 429, "too_many_attempts");
        await Error(await other.PostAsJsonAsync(Path, new
        {
            currentPassword = trial.Password, newPassword = next, confirmPassword = next, userId = Guid.NewGuid()
        }), 400, "invalid_request");
        Assert.Equal(200, (int)(await first.GetAsync("users/me")).StatusCode);
        Assert.Equal(200, (int)(await second.GetAsync("users/me")).StatusCode);
        Assert.Equal(200, (int)(await Login(guest, trial.Password)).StatusCode);
        await app.WithDatabase(async db =>
        {
            Assert.Equal(0, await db.Sessions.CountAsync(s => s.RevokedAtUtc != null));
            Assert.Equal(8, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.denied"));
            Assert.False(await db.AuditLogs.AnyAsync(e => e.Action == "auth.password.changed"));
        });
    }

    [Fact]
    public async Task ConcurrentChangesAndOldLoginLeaveNoLiveOldSession()
    {
        await using var app = new ApiFactory(trial);
        using var first = await app.SignIn("customer");
        using var second = await app.SignIn("customer");
        using var guest = Guest(app);
        string left = NewSecret(), right = NewSecret();
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<HttpResponseMessage> Race(Func<Task<HttpResponseMessage>> command)
        {
            await start.Task;
            return await command();
        }
        var tasks = new[] { Race(() => Change(first, left)), Race(() => Change(second, right)),
            Race(() => Login(guest, trial.Password)) };
        start.SetResult();
        var results = await Task.WhenAll(tasks);
        int[] statuses = results.Select(r => (int)r.StatusCode).ToArray();
        Assert.Single(statuses.Take(2), status => status == 204);
        Assert.All(statuses.Take(2), status => Assert.True(status is 204 or 401 or 409));
        Assert.True(statuses[2] is 200 or 401);
        await app.WithDatabase(async db =>
        {
            Assert.False(await db.Sessions.AnyAsync(s => s.RevokedAtUtc == null));
            Assert.Equal(1, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.changed"));
        });
        Assert.Equal(200, (int)(await Login(guest, statuses[0] == 204 ? left : right)).StatusCode);
    }

    [Fact]
    public async Task FailedAuditRollsBackIdentityAndRevocations()
    {
        await using var app = new ApiFactory(trial);
        using var first = await app.SignIn("customer");
        using var second = await app.SignIn("customer");
        using var guest = Guest(app);
        await app.WithDatabase(db => db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER RejectChange BEFORE INSERT ON AuditLogs
            WHEN NEW.Action = 'auth.password.changed'
            BEGIN SELECT RAISE(ABORT, 'test'); END;
            """));
        var next = NewSecret();
        await Error(await Change(first, next), 500, "server_error");
        Assert.Equal(200, (int)(await first.GetAsync("users/me")).StatusCode);
        Assert.Equal(200, (int)(await second.GetAsync("users/me")).StatusCode);
        await Error(await Login(guest, next), 401, "session_invalid");
        Assert.Equal(200, (int)(await Login(guest, trial.Password)).StatusCode);
        await app.WithDatabase(async db =>
        {
            Assert.False(await db.AuditLogs.AnyAsync(e => e.Action == "auth.password.changed"));
            Assert.True(await db.AuditLogs.AnyAsync(e => e.Action == "auth.password.denied" && e.Status == 500));
        });
    }

    // Ngắt kết nối đúng lúc Identity vừa kiểm tra xong mật khẩu, rồi chờ máy chủ xử lý hết yêu cầu.
    private static async Task Abort(PasswordProbe probe, PasswordVerificationResult expected,
        Func<CancellationToken, Task<HttpResponseMessage>> send)
    {
        using var client = new CancellationTokenSource();
        var done = new TaskCompletionSource<PasswordVerificationResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        probe.Once((result, http, _) =>
        {
            http.Response.OnCompleted(() => { done.TrySetResult(result); return Task.CompletedTask; });
            client.Cancel();
            Assert.True(http.RequestAborted.WaitHandle.WaitOne(TimeSpan.FromSeconds(10)));
        });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => send(client.Token));
        Assert.Equal(expected, await done.Task.WaitAsync(TimeSpan.FromSeconds(20)));
    }

    [Fact]
    public async Task Bug003AbortedLoginsAreAuditedForEveryIdentityCount()
    {
        var probe = new PasswordProbe();
        await using var app = new ApiFactory(trial, probe: probe);
        using var guest = Guest(app);
        Task Try(string user, string password, PasswordVerificationResult expected) => Abort(probe, expected,
            ct => guest.PostAsJsonAsync("auth/login", new { userName = $"demo.{user}", password }, ct));
        for (int i = 1; i <= 5; i++)
        {
            await Try("customer", NewSecret(), PasswordVerificationResult.Failed);
            await app.WithDatabase(async db =>
            {
                var user = await db.Users.SingleAsync(u => u.UserName == "demo.customer");
                Assert.Equal(i % 5, user.AccessFailedCount);
                Assert.Equal(i == 5, user.LockoutEnd is not null);
                Assert.Equal(i, await db.AuditLogs.CountAsync(e => e.Action == "Login" && e.Status == 401 && e.UserId == user.Id));
            });
        }
        await Try("a", trial.Password, PasswordVerificationResult.Success);
        await app.WithDatabase(async db =>
        {
            var id = (await db.Users.SingleAsync(u => u.UserName == "demo.a")).Id;
            Assert.Equal(200, (await db.AuditLogs.SingleAsync(e => e.UserId == id)).Status);
        });
    }

    [Fact]
    public async Task Bug003AbortedPasswordChangesAreAuditedOnce()
    {
        var probe = new PasswordProbe();
        await using var app = new ApiFactory(trial, probe: probe);
        using var client = await app.SignIn("customer");
        using var guest = Guest(app);
        string next = NewSecret();
        Task Try(string current, PasswordVerificationResult expected) => Abort(probe, expected,
            ct => client.PostAsJsonAsync(Path, new PasswordInput(current, next, next), ct));
        await Try(NewSecret(), PasswordVerificationResult.Failed);
        await app.WithDatabase(async db =>
        {
            var row = await db.AuditLogs.SingleAsync(e => e.Action.StartsWith("auth.password."));
            Assert.Equal(("auth.password.denied", 400), (row.Action, row.Status));
            Assert.Equal((await db.Users.SingleAsync(u => u.UserName == "demo.customer")).Id, row.UserId);
        });
        Assert.Equal(200, (int)(await client.GetAsync("users/me")).StatusCode);
        // Lỗi máy chủ sau khi trình duyệt đã ngắt vẫn hoàn tác và để lại một dòng từ chối.
        await app.WithDatabase(db => db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER RejectChange BEFORE INSERT ON AuditLogs
            WHEN NEW.Action = 'auth.password.changed'
            BEGIN SELECT RAISE(ABORT, 'test'); END;
            """));
        await Try(trial.Password, PasswordVerificationResult.Success);
        await app.WithDatabase(async db =>
        {
            Assert.Equal(1, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.denied" && e.Status == 500));
            Assert.Equal(2, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.denied"));
            await db.Database.ExecuteSqlRawAsync("DROP TRIGGER RejectChange");
        });
        Assert.Equal(200, (int)(await Login(guest, trial.Password)).StatusCode);
        await Try(trial.Password, PasswordVerificationResult.Success);
        await app.WithDatabase(async db =>
        {
            Assert.Equal(1, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.changed" && e.Status == 204));
            Assert.Equal(2, await db.AuditLogs.CountAsync(e => e.Action == "auth.password.denied"));
            Assert.False(await db.Sessions.AnyAsync(s => s.RevokedAtUtc == null));
        });
        Assert.Equal(200, (int)(await Login(guest, next)).StatusCode);
    }

    [Fact]
    public async Task Bug003WrongContentTypeIsAuditedAsPasswordDenial()
    {
        await using var app = new ApiFactory(trial);
        using var client = await app.SignIn("customer");
        using var guest = Guest(app);
        foreach (var (sender, path) in new[] { (client, Path), (client, Path + "/"), (guest, Path) })
            await Error(await sender.PostAsync(path, new StringContent("{}", Encoding.UTF8, "text/plain")), 415, "invalid_request");
        await app.WithDatabase(async db =>
        {
            var id = (await db.Users.SingleAsync(u => u.UserName == "demo.customer")).Id;
            var rows = await db.AuditLogs.Where(e => e.Action != "Login").OrderBy(e => e.Id).ToListAsync();
            Assert.Equal(new[] { id, id, null }, rows.Select(e => e.UserId));
            Assert.All(rows, e => Assert.Equal(("auth.password.denied", 415, "Account"), (e.Action, e.Status, e.Resource)));
        });
    }

    [Fact]
    public async Task Bug006OldLoginVerifiedBeforeChangeCommitsGetsNoSession()
    {
        var probe = new PasswordProbe();
        await using var app = new ApiFactory(trial, probe: probe);
        using var client = await app.SignIn("customer");
        using var guest = Guest(app);
        string next = NewSecret();
        PasswordVerificationResult? verified = null;
        int changed = 0;
        probe.Once((result, _, _) =>
        {
            verified = result;
            changed = (int)Task.Run(() => Change(client, next)).GetAwaiter().GetResult().StatusCode;
        });
        await Error(await Login(guest, trial.Password), 401, "session_invalid");
        Assert.Equal(PasswordVerificationResult.Success, verified);
        Assert.Equal(204, changed);
        await app.WithDatabase(async db =>
        {
            Assert.False(await db.Sessions.AnyAsync(s => s.RevokedAtUtc == null));
            Assert.Equal(1, await db.AuditLogs.CountAsync(e => e.Action == "Login" && e.Status == 401));
        });
        Assert.Equal(200, (int)(await Login(guest, next)).StatusCode);
    }

    [Fact]
    public async Task ConflictingAccountUpdateReturns409AndRollsBack()
    {
        var probe = new PasswordProbe();
        await using var app = new ApiFactory(trial, probe: probe);
        using var client = await app.SignIn("customer");
        using var guest = Guest(app);
        string next = NewSecret();
        // SQLite khóa ghi suốt giao dịch đổi mật khẩu, nên mô phỏng bên ghi khác bằng chính kết nối đó.
        probe.Once((_, _, db) => Assert.Equal(1, db.Database.ExecuteSqlRaw(
            "UPDATE AspNetUsers SET ConcurrencyStamp = 'other' WHERE UserName = 'demo.customer'")));
        await Error(await Change(client, next), 409, "password_conflict");
        Assert.Equal(200, (int)(await client.GetAsync("users/me")).StatusCode);
        await Error(await Login(guest, next), 401, "session_invalid");
        Assert.Equal(200, (int)(await Login(guest, trial.Password)).StatusCode);
        await app.WithDatabase(async db =>
        {
            Assert.Equal(409, (await db.AuditLogs.SingleAsync(e => e.Action.StartsWith("auth.password."))).Status);
            Assert.False(await db.Users.AnyAsync(u => u.ConcurrencyStamp == "other"));
        });
    }
}
