using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Elms.Application;
using Elms.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Elms.Tests;

public sealed class ApiTests : IDisposable
{
    private readonly Trial trial = new();
    public void Dispose() => trial.Dispose();

    private static async Task Check(HttpResponseMessage response, int expected)
    {
        Assert.Equal(expected, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        if (expected < 400) return;
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(expected, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrEmpty(problem.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task ScopeMatrixAndQueries()
    {
        await using var app = new ApiFactory(trial);
        using var global = await app.SignIn("global");
        var rows = (await global.GetFromJsonAsync<BranchPage>("branches"))!;
        Assert.Equal(new[] { "DEMO-A", "DEMO-B" }, rows.Items.Select(i => i.Code));
        var a = rows.Items[0];
        var b = rows.Items[1];
        Assert.Equal("DEMO-B", (await global.GetFromJsonAsync<BranchPage>("branches?pageSize=1&sort=-name"))!.Items.Single().Code);
        Assert.Equal(b, (await global.GetFromJsonAsync<BranchPage>("branches?search=CHI%20NH%C3%81NH%20B"))!.Items.Single());
        Assert.Equal(a, (await global.GetFromJsonAsync<BranchPage>("branches?code=demo-a"))!.Items.Single());
        foreach (var invalid in new[] { "page=-1", "page=x", "pageSize=0", "pageSize=101", "sort=bad", "sort=name&sort=code", "branchIds=A" })
            await Check(await global.GetAsync("branches?" + invalid), 400);
        foreach (var (suffix, count, first, second) in new[]
        {
            ("global", 2, 200, 200), ("a", 1, 200, 404), ("ab", 2, 200, 200),
            ("empty", 0, 404, 404), ("assigned", -1, 403, 403), ("customer", -1, 403, 403)
        })
        {
            using var client = await app.SignIn(suffix);
            var profile = (await client.GetFromJsonAsync<Profile>("users/me"))!;
            Assert.Equal(Math.Max(count, 0), profile.BranchIds.Length);
            Assert.Equal(count >= 0, profile.Permissions.Contains("branch.read"));
            var response = await client.GetAsync("branches");
            await Check(response, count < 0 ? 403 : 200);
            if (count >= 0)
            {
                var page = (await response.Content.ReadFromJsonAsync<BranchPage>())!;
                Assert.Equal(count, page.TotalCount);
                Assert.Equal(rows.Items.Take(count), page.Items);
                Assert.Equal(count > 0 ? 1 : 0, page.TotalPages);
            }
            await Check(await client.GetAsync($"branches/{a.Id}"), first);
            await Check(await client.GetAsync($"branches/{b.Id}"), second);
            await Check(await client.GetAsync($"branches/{Guid.NewGuid()}"), count < 0 ? 403 : 404);
        }
        using var limited = await app.SignIn("a");
        Assert.Equal(0, (await limited.GetFromJsonAsync<BranchPage>("branches?search=DEMO-B"))!.TotalCount);
        await app.WithDatabase(async db =>
        {
            var id = (await db.Users.SingleAsync(u => u.UserName == "demo.a")).Id;
            await db.Assignments.Where(x => x.UserId == id).ExecuteDeleteAsync();
        });
        await Check(await limited.GetAsync($"branches/{a.Id}"), 404);
        Assert.Empty((await limited.GetFromJsonAsync<BranchPage>("branches"))!.Items);
    }

    [Fact]
    public async Task DenialsLockoutAndRateLimit()
    {
        await using var app = new ApiFactory(trial);
        using var client = app.CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/") });
        await Check(await client.GetAsync("branches"), 401);
        await Check(await client.GetAsync($"branches/{Guid.NewGuid()}"), 401);
        async Task Login(string name, string password, int status) =>
            await Check(await client.PostAsJsonAsync("auth/login", new { userName = name, password }), status);
        await Login("", trial.Password, 400);
        await Login("demo.a", " ", 400);
        foreach (var name in new[] { "demo.locked", "demo.inactive", "demo.unknown" })
            await Login(name, trial.Password, 401);
        for (int i = 0; i < 5; i++) await Login("demo.a", Guid.NewGuid().ToString(), 401);
        await Login("demo.a", trial.Password, 401);
        await app.WithDatabase(async db =>
        {
            var account = await db.Users.SingleAsync(u => u.UserName == "demo.a");
            Assert.InRange(account.LockoutEnd!.Value, DateTimeOffset.UtcNow.AddMinutes(4), DateTimeOffset.UtcNow.AddMinutes(5));
        });
        for (int i = 11; i < 30; i++) await Login("", "", 400);
        await Login("demo.global", trial.Password, 429);
    }

    [Fact]
    public async Task RestartAndRevokedSessions()
    {
        Guid a;
        string token;
        await using (var app = new ApiFactory(trial))
        {
            using var client = await app.SignIn("a");
            using var parallel = await app.SignIn("a");
            a = (await client.GetFromJsonAsync<BranchPage>("branches"))!.Items.Single().Id;
            token = client.DefaultRequestHeaders.Authorization!.Parameter!;
            await Check(await client.PostAsync("auth/logout", null), 204);
            await Check(await client.GetAsync("users/me"), 401);
            await Check(await client.PostAsync("auth/logout", null), 401);
            await Check(await parallel.GetAsync("users/me"), 200);
            await app.WithDatabase(async db =>
            {
                await db.Sessions.Where(s => s.RevokedAtUtc == null)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.ExpiresAtUtc, DateTime.UtcNow.AddMinutes(-1)));
                await db.Assignments.Where(x => x.BranchId == a).ExecuteDeleteAsync();
            });
            await Check(await parallel.GetAsync("branches"), 401);
        }
        await using var restarted = new ApiFactory(trial);
        using var viewer = await restarted.SignIn("a");
        await Check(await viewer.GetAsync($"branches/{a}"), 404);
        using var assigned = await restarted.SignIn("assigned");
        await Check(await assigned.GetAsync("branches"), 403);
        await Check(await viewer.PostAsJsonAsync("auth/login", new { userName = "invalid-user", password = trial.Password }), 401);
        viewer.DefaultRequestHeaders.Authorization = new("Bearer", token);
        await Check(await viewer.GetAsync("branches"), 401);
        await restarted.WithDatabase(async db =>
        {
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal(2, await db.Branches.CountAsync());
            Assert.Equal(a, (await db.Branches.SingleAsync(b => b.Code == "DEMO-A")).Id);
            Assert.Equal(8, await db.Users.CountAsync());
            var logs = await db.AuditLogs.ToListAsync();
            Assert.Contains(logs, r => r.Action == "Login" && r.Status == 200);
            Assert.Contains(logs, r => r.Action == "Login" && r.Status == 401);
            Assert.Contains(logs, r => r.Action == "Logout" && r.Status == 204);
            Assert.Contains(logs, r => r.Status == 403);
            Assert.Contains(logs, r => r.Status == 404 && r.ResourceId == a);
            Assert.All(logs, r => Assert.False(string.IsNullOrWhiteSpace(r.TraceId)));
            var serialized = JsonSerializer.Serialize(logs);
            Assert.True(!serialized.Contains(token) && !serialized.Contains(trial.Password) && !serialized.Contains("invalid-user"));
        });
    }

    [Fact]
    public async Task LiveAccountAndContract()
    {
        await using var app = new ApiFactory(trial);
        using var client = await app.SignIn("global");
        var openApi = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        Assert.Equal(15, openApi.GetProperty("paths").EnumerateObject().Count());
        Assert.True(openApi.GetProperty("paths").TryGetProperty("/api/v1/auth/change-password", out _));
        await Check(await client.PostAsJsonAsync("auth/login", new
            { userName = "demo.global", password = trial.Password, scope = "Global" }), 400);
        await app.WithDatabase(async db =>
        {
            var account = await db.Users.SingleAsync(u => u.UserName == "demo.global");
            account.Working = false;
            await db.SaveChangesAsync();
            await db.Database.OpenConnectionAsync();
            using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "PRAGMA journal_mode";
            Assert.Equal("wal", await command.ExecuteScalarAsync());
            command.CommandText = "PRAGMA foreign_keys";
            Assert.Equal(1L, await command.ExecuteScalarAsync());
        });
        await Check(await client.GetAsync("users/me"), 401);
    }

    [Fact]
    public async Task ProductionDoesNotSeed()
    {
        await using var production = new ApiFactory(trial, "Production");
        await production.WithDatabase(async db =>
        {
            Assert.False(await db.Users.AnyAsync());
            Assert.False(await db.Branches.AnyAsync());
        });
    }
}
