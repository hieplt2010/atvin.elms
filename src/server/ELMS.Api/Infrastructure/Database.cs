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

    public static async Task InitializeAsync(IServiceProvider services, string? password, bool admin = false)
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

        async Task<(Role Role, Scope Scope, string? Branch)> AddRole(string name, Scope kind, string? branch = null,
            string[]? keys = null, string[]? delegable = null)
        {
            if (await roles.FindByNameAsync(name) is { } existing) return (existing, kind, branch);
            var role = new Role { Name = name, DisplayName = name };
            await using var tx = await db.Database.BeginTransactionAsync();
            Check(await roles.CreateAsync(role));
            foreach (var key in keys ?? [])
                db.RoleClaims.Add(new IdentityRoleClaim<string> { RoleId = role.Id, ClaimType = "permission", ClaimValue = key });
            foreach (var key in delegable ?? [])
                db.DelegablePermissions.Add(new DelegablePermission { RoleId = role.Id, PermissionKey = key });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (role, kind, branch);
        }
        string[] read = [Access.Permission];
        var global = await AddRole("GlobalReader", Scope.Global, null, read);
        var a = await AddRole("BranchReaderA", Scope.Branch, "DEMO-A", read);
        var b = await AddRole("BranchReaderB", Scope.Branch, "DEMO-B", read);
        var assigned = await AddRole("Technician", Scope.Assigned);
        var customer = await AddRole("Customer", Scope.Customer);
        var branches = await db.Branches.ToDictionaryAsync(x => x.Code, x => x.Id);
        async Task AddUser(string suffix, params (Role Role, Scope Scope, string? Branch)[] grants)
        {
            string name = $"demo.{suffix}";
            if (await users.FindByNameAsync(name) is not null) return;
            var account = new Account
            {
                UserName = name, Working = suffix != "inactive",
                ManagementBranchId = suffix == "admin.a" ? branches["DEMO-A"] : null,
                LockoutEnd = suffix == "locked" ? DateTimeOffset.MaxValue : null
            };
            await using var tx = await db.Database.BeginTransactionAsync();
            Check(await users.CreateAsync(account, password));
            Check(await users.AddToRolesAsync(account, grants.Select(g => g.Role.Name!)));
            foreach (var (role, scope, branch) in grants)
            {
                db.MembershipScopes.Add(new MembershipScope { UserId = account.Id, RoleId = role.Id, Scope = scope });
                if (branch is not null && suffix != "empty")
                    db.Assignments.Add(new Assignment { UserId = account.Id, RoleId = role.Id, BranchId = branches[branch] });
            }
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
        if (!admin) return;
        string[] all = Permissions.All.Select(p => p.Key).ToArray();
        await AddUser("admin", await AddRole("DemoGlobalAdmin", Scope.Global, null, all, all));
        await AddUser("admin.a", await AddRole("DemoBranchAdmin", Scope.Branch, "DEMO-A",
            [Permissions.BranchRead, Permissions.UserRead, Permissions.UserCreate, Permissions.GrantRead, Permissions.GrantUpdate],
            [Permissions.BranchRead, Permissions.BranchUpdate]));
    }
}
