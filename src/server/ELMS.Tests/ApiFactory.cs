using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Elms.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Elms.Tests;

public sealed class Trial : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("elms-");
    public string Password { get; } = "Aa9!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(18));
    public string Key { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    public string FileName => Path.Combine(root.FullName, "trial.db");
    public void Dispose() => root.Delete(true);
}

public sealed class ApiFactory(Trial trial, string environment = "Development") : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("ELMS_DB_PATH", trial.FileName);
        builder.UseSetting("ELMS_SEED_DEMO", "true");
        builder.UseSetting("ELMS_DEMO_PASSWORD", trial.Password);
        builder.UseSetting("ELMS_JWT_KEY", trial.Key);
    }

    public async Task WithDatabase(Func<ElmsDb, Task> action)
    {
        using var scope = Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<ElmsDb>());
    }

    public async Task<HttpClient> SignIn(string user)
    {
        var client = CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/") });
        var response = await client.PostAsJsonAsync("auth/login", new { userName = $"demo.{user}", password = trial.Password });
        response.EnsureSuccessStatusCode();
        var token = (await response.Content.ReadFromJsonAsync<Token>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }

    private record Token(string AccessToken);
}
