using System.Collections.Concurrent;
using System.Data.Common;
using Elms.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Elms.Tests;

// BUG-007. Ngắt kết nối ngay trước một câu SQL xác định, không phụ thuộc đồng hồ.
public sealed class AbortTests : IDisposable
{
    private readonly Trial trial = new();
    private readonly SqlProbe probe = new(new HttpContextAccessor());
    public void Dispose() => trial.Dispose();

    private ApiFactory App() => new(trial, configure: services => services.AddHttpContextAccessor()
        .AddSingleton<ILoggerProvider>(probe).ConfigureDbContext<ElmsDb>(o => o.AddInterceptors(probe)));

    private Task Abort(string sql, Func<CancellationToken, Task<HttpResponseMessage>> send) => probe.Abort(sql, send);

    [Theory]
    [InlineData("customer", false, "AspNetUserRoles", 403, "Branches")]
    [InlineData("customer", false, "\"Assignments\"", 403, "Branches")]
    [InlineData("customer", true, "AspNetUserRoles", 403, "Branch")]
    [InlineData("a", true, "FROM \"Branches\"", 404, "Branch")]
    public async Task Bug007AbortedDenialIsAuditedOnce(string user, bool detail, string sql, int status, string resource)
    {
        await using var app = App();
        using var client = await app.SignIn(user);
        Guid id = default;
        string actor = "";
        await app.WithDatabase(async db =>
        {
            id = (await db.Branches.SingleAsync(b => b.Code == "DEMO-B")).Id;
            actor = (await db.Users.SingleAsync(u => u.UserName == $"demo.{user}")).Id;
        });
        await Abort(sql, ct => client.GetAsync(detail ? $"branches/{id}" : "branches", ct));
        await app.WithDatabase(async db =>
        {
            var row = Assert.Single(await db.AuditLogs.Where(e => e.Action == "AccessDenied").ToListAsync());
            Assert.Equal((status, resource, actor, detail ? id : (Guid?)null), (row.Status, row.Resource, row.UserId, row.ResourceId));
        });
    }

    [Fact]
    public async Task Bug007AbortedLogoutStillRevokesAndAudits()
    {
        await using var app = App();
        using var client = await app.SignIn("a");
        await Abort("UPDATE \"Sessions\"", ct => client.PostAsync("auth/logout", null, ct));
        await app.WithDatabase(async db =>
        {
            Assert.NotNull((await db.Sessions.SingleAsync()).RevokedAtUtc);
            Assert.Equal(204, Assert.Single(await db.AuditLogs.Where(e => e.Action != "Login").ToListAsync()).Status);
        });
        Assert.Equal(401, (int)(await client.GetAsync("users/me")).StatusCode);
    }

    [Theory]
    [InlineData("SELECT COUNT(*)")]
    [InlineData("LIMIT @")]
    public async Task Bug007AllowedListIsCanceledWithoutDenialOrError(string sql)
    {
        await using var app = App();
        using var client = await app.SignIn("a");
        await Abort(sql, ct => client.GetAsync("branches", ct));
        Assert.Contains(sql, Assert.Single(probe.Canceled));
        Assert.Empty(probe.Errors);
        await app.WithDatabase(async db => Assert.False(await db.AuditLogs.AnyAsync(e => e.Action != "Login")));
    }
}

public sealed class SqlProbe(IHttpContextAccessor http) : DbCommandInterceptor, ILoggerProvider, ILogger
{
    private (string Sql, Action<HttpContext> Run)? next;
    public ConcurrentQueue<string> Canceled { get; } = [];
    public ConcurrentQueue<string> Errors { get; } = [];
    public void Once(string sql, Action<HttpContext> run) => next = (sql, run);

    public async Task Abort<T>(string sql, Func<CancellationToken, Task<T>> send)
    {
        using var client = new CancellationTokenSource();
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Once(sql, http =>
        {
            http.Response.OnCompleted(() => { done.TrySetResult(); return Task.CompletedTask; });
            client.Cancel();
            Assert.True(http.RequestAborted.WaitHandle.WaitOne(TimeSpan.FromSeconds(10)));
        });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => send(client.Token));
        await done.Task.WaitAsync(TimeSpan.FromSeconds(20));
    }

    private void Before(DbCommand command)
    {
        if (next is not { } step || http.HttpContext is not { } context || !command.CommandText.Contains(step.Sql)) return;
        next = null;
        step.Run(context);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData data,
        InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        Before(command);
        return new(result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData data,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Before(command);
        return new(result);
    }

    public override Task CommandCanceledAsync(DbCommand command, CommandEndEventData data, CancellationToken cancellationToken = default)
    {
        Canceled.Enqueue(command.CommandText);
        return Task.CompletedTask;
    }

    public ILogger CreateLogger(string categoryName) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => level >= LogLevel.Error;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> format)
    {
        if (IsEnabled(level)) Errors.Enqueue(format(state, error));
    }
    public void Dispose() { }
}
