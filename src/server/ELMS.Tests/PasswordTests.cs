using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Elms.Application;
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
}
