using Elms.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elms.Infrastructure;

public sealed class DesignFactory : IDesignTimeDbContextFactory<ElmsDb>
{
    public ElmsDb CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ElmsDb>().UseSqlite(Database.Connection(
            Environment.GetEnvironmentVariable("ELMS_DB_PATH") ?? throw new InvalidOperationException("ELMS_DB_PATH"))).Options);
}

public static class Database
{
    public static string Connection(string path) => new SqliteConnectionStringBuilder
    {
        DataSource = Path.GetFullPath(path),
        DefaultTimeout = 5,
        ForeignKeys = true,
        Pooling = false
    }.ToString();

    public static async Task InitializeAsync(IServiceProvider services, string? password)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ElmsDb>();
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
        if (password is null) return;

        var users = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        static void Check(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException("Kiểm tra ELMS_DEMO_PASSWORD và cấu hình dữ liệu thử.");
        }
        foreach (string code in new[] { "DEMO-A", "DEMO-B" })
            if (!await db.Branches.AnyAsync(b => b.Code == code))
                db.Branches.Add(new Branch { Code = code, Name = $"Chi nhánh {code[^1]}" });
        await db.SaveChangesAsync();

        async Task<Role> AddRole(string name, Scope kind)
        {
            if (await roles.FindByNameAsync(name) is { } existing) return existing;
            var role = new Role { Name = name, Scope = kind };
            await using var tx = await db.Database.BeginTransactionAsync();
            Check(await roles.CreateAsync(role));
            if (kind is Scope.Global or Scope.Branch)
                Check(await roles.AddClaimAsync(role, new("permission", Access.Permission)));
            await tx.CommitAsync();
            return role;
        }
        var global = await AddRole("GlobalReader", Scope.Global);
        var a = await AddRole("BranchReaderA", Scope.Branch);
        var b = await AddRole("BranchReaderB", Scope.Branch);
        var assigned = await AddRole("Technician", Scope.Assigned);
        var customer = await AddRole("Customer", Scope.Customer);
        var branches = await db.Branches.ToDictionaryAsync(x => x.Code, x => x.Id);
        async Task AddUser(string suffix, params Role[] grants)
        {
            string name = $"demo.{suffix}";
            if (await users.FindByNameAsync(name) is not null) return;
            var account = new Account
            {
                UserName = name, Working = suffix != "inactive",
                LockoutEnd = suffix == "locked" ? DateTimeOffset.MaxValue : null
            };
            await using var tx = await db.Database.BeginTransactionAsync();
            Check(await users.CreateAsync(account, password));
            Check(await users.AddToRolesAsync(account, grants.Select(g => g.Name!)));
            if (suffix != "empty")
                foreach (var grant in grants.Where(g => g.Scope == Scope.Branch))
                    db.Assignments.Add(new Assignment
                    {
                        UserId = account.Id, RoleId = grant.Id,
                        BranchId = branches[grant == a ? "DEMO-A" : "DEMO-B"]
                    });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        await AddUser("global", global);
        await AddUser("a", a);
        await AddUser("ab", a, b);
        await AddUser("empty", a);
        await AddUser("assigned", assigned);
        await AddUser("customer", customer);
        await AddUser("locked", global);
        await AddUser("inactive", global);
    }
}
