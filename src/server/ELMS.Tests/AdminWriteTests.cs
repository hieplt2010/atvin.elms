using System.Text.Json;
using Elms.Application;
using Elms.Domain;
using Elms.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using static Elms.Tests.AdminLab;

namespace Elms.Tests;

// ELMS-010C.1. Nhật ký, giao dịch, cạnh tranh và migration.
public sealed class AdminWriteTests : IDisposable
{
    private const string Read = "branch.read", Edit = "branch.update";
    private readonly Trial trial = new();
    public void Dispose() => trial.Dispose();

    private sealed record Command(string Method, string Path, object Body, int Status, string Action, string Resource, string WriteSql);

    // Sáu lệnh ghi hợp lệ trên dữ liệu mới, dùng chung cho nhật ký, ngắt kết nối và hoàn tác.
    private async Task<Command[]> Commands(AdminLab lab)
    {
        string mark = Guid.NewGuid().ToString("N")[..8];
        string role = await lab.Role("R" + mark, [Read]), user = await lab.User("t" + mark, lab.A, (role, Scope.Branch, [lab.B]));
        var branch = await lab.Read(db => db.Branches.Where(b => b.Id == lab.A).Select(b => EF.Property<Guid>(b, "Version")).SingleAsync());
        return
        [
            new("POST", "users", new { userName = "n" + mark, managementBranchId = lab.A, initialPassword = trial.Password, confirmPassword = trial.Password },
                201, "user.created", "User", "INSERT INTO \"AspNetUsers\""),
            new("POST", "roles", new { code = "N" + mark, displayName = "Mới" }, 201, "role.created", "Role", "INSERT INTO \"AspNetRoles\""),
            new("PUT", $"users/{user}/roles", await lab.Grants(user, Grant(role, "Branch", lab.A)), 204, "user.grants.updated", "User", "UPDATE \"AspNetUsers\""),
            new("PUT", $"roles/{role}", new { displayName = "Tên " + mark, version = await lab.RoleVersion(role) }, 204, "role.updated", "Role", "UPDATE \"AspNetRoles\""),
            new("PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Edit }, version = await lab.RoleVersion(role) }, 204,
                "role.permissions.updated", "Role", "UPDATE \"AspNetRoles\""),
            new("POST", $"branches/{lab.A}/rename", new { name = "Tên " + mark, version = branch }, 204, "branch.renamed", "Branch", "UPDATE \"Branches\"")
        ];
    }

    [Fact]
    public async Task Tc04a04dSuccessAuditNamesActorTargetScopeAndChanges()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        string actor = await lab.UserId("demo.admin");
        string reader = await lab.Role("Reader", [Read]), editor = await lab.Role("Editor", [Edit]), user = await lab.User("ua", lab.A);
        async Task<AuditEntry> Run(string method, string path, object body, int status, string action, string resource, string? id = null)
        {
            long last = await lab.LastAudit();
            var reply = await Ok(admin, method, path, body, status);
            var row = Assert.Single(await lab.Audits(last));
            Assert.Equal((action, status, actor, resource), (row.Action, row.Status, row.UserId, row.Resource));
            Assert.Equal(id ?? reply.Id, row.ResourceKey);
            Assert.Equal(row.ResourceKey, row.ResourceId.ToString());
            Assert.False(string.IsNullOrWhiteSpace(row.Summary) || string.IsNullOrWhiteSpace(row.TraceId));
            return row;
        }
        string secret = Secret();
        var created = await Run("POST", "users", new { userName = "rieng.tu", managementBranchId = lab.A, initialPassword = secret, confirmPassword = secret }, 201, "user.created", "User");
        Assert.Equal((lab.A, $"{{\"managementBranchId\":\"{lab.A}\"}}"), (created.BranchId!.Value, created.ChangesJson));
        var role = await Run("POST", "roles", new { code = "Moi", displayName = "Vai trò mới" }, 201, "role.created", "Role");
        Assert.Equal("{\"code\":\"Moi\",\"displayName\":\"Vai trò mới\"}", role.ChangesJson);
        string moi = role.ResourceKey!;
        Assert.Equal("{\"displayName\":{\"before\":\"Vai trò mới\",\"after\":\"Đổi\"}}", (await Run("PUT", $"roles/{moi}",
            new { displayName = "Đổi", version = await lab.RoleVersion(moi) }, 204, "role.updated", "Role", moi)).ChangesJson);
        Assert.Equal("{\"added\":[\"branch.update\"],\"removed\":[]}", (await Run("PUT", $"roles/{moi}/permissions",
            new { permissionKeys = new[] { Edit }, version = await lab.RoleVersion(moi) }, 204, "role.permissions.updated", "Role", moi)).ChangesJson);
        var version = (await Ok(admin, "GET", $"branches/{lab.B}/edit-version")).Version;
        var renamed = await Run("POST", $"branches/{lab.B}/rename", new { name = "Bắc", version }, 204, "branch.renamed", "Branch", lab.B.ToString());
        Assert.Equal((lab.B, "{\"name\":{\"before\":\"Chi nhánh B\",\"after\":\"Bắc\"}}"), (renamed.BranchId!.Value, renamed.ChangesJson));

        async Task<AuditEntry> Save(params object[] grants) =>
            await Run("PUT", $"users/{user}/roles", await lab.Grants(user, grants), 204, "user.grants.updated", "User", user);
        var add = await Save(Grant(reader, "Branch", lab.A));
        Assert.Equal(lab.A, add.BranchId);
        Assert.Equal($"{{\"added\":[{{\"roleId\":\"{reader}\",\"permissionKeys\":[\"branch.read\"],\"scope\":\"Branch\",\"branchIds\":[\"{lab.A}\"]}}],\"removed\":[],\"changed\":[]}}", add.ChangesJson);
        var mix = await Save(Grant(reader, "Branch", lab.A, lab.B), Grant(editor, "Global"));
        Assert.Null(mix.BranchId);
        var change = JsonDocument.Parse(mix.ChangesJson!).RootElement.GetProperty("changed")[0];
        Assert.Equal([lab.A], change.GetProperty("before").GetProperty("branchIds").EnumerateArray().Select(x => x.GetGuid()));
        Assert.Equal(new[] { lab.A, lab.B }.Order(), change.GetProperty("after").GetProperty("branchIds").EnumerateArray().Select(x => x.GetGuid()));
        Assert.Equal(2, JsonDocument.Parse((await Save()).ChangesJson!).RootElement.GetProperty("removed").GetArrayLength());

        await lab.App.WithDatabase(async db =>
        {
            Assert.Equal(actor, await db.Users.Where(u => u.Id == user).Select(u => EF.Property<string>(u, "UpdatedBy")).SingleAsync());
            Assert.Equal(actor, await db.Users.Where(u => u.Id == created.ResourceKey).Select(u => EF.Property<string>(u, "CreatedBy")).SingleAsync());
            Assert.Equal(actor, await db.Roles.Where(r => r.Id == moi).Select(r => EF.Property<string>(r, "UpdatedBy")).SingleAsync());
            Assert.Equal(actor, await db.Branches.Where(b => b.Id == lab.B).Select(b => EF.Property<string>(b, "UpdatedBy")).SingleAsync());
        });
        // TC-010C-04d
        string logs = JsonSerializer.Serialize(await lab.Audits(0)), data = await lab.Snapshot();
        string token = admin.DefaultRequestHeaders.Authorization!.Parameter!;
        foreach (var hidden in new[] { secret, trial.Password, token })
            Assert.True(!logs.Contains(hidden) && !data.Contains(hidden));
        Assert.DoesNotContain("rieng.tu", logs);
        Assert.DoesNotContain("demo.", logs);
    }

    [Fact]
    public async Task Tc04bAbortedCommandsStillDecideAndAudit()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        using var outsider = await lab.App.SignIn("a");
        foreach (var command in await Commands(lab))
        {
            string before = await lab.Snapshot();
            long last = await lab.LastAudit();
            await lab.Sql.Abort("AspNetUserRoles", ct => Send(outsider, command.Method, command.Path, command.Body, ct));
            Assert.Equal(before, await lab.Snapshot());
            await lab.DeniedOnce(last, command.Method, command.Path, 403, "forbidden", command.Action);
        }
        // Tạo lại dữ liệu trước mỗi lệnh vì lệnh trước đổi version của cùng vai trò.
        for (int i = 0; i < 6; i++)
        {
            var command = (await Commands(lab))[i];
            string before = await lab.Snapshot();
            long last = await lab.LastAudit();
            await lab.Sql.Abort(command.WriteSql, ct => Send(admin, command.Method, command.Path, command.Body, ct));
            var row = Assert.Single(await lab.Audits(last));
            Assert.Equal((command.Action, command.Status), (row.Action, row.Status));
            Assert.NotEqual(before, await lab.Snapshot());
        }
        // Từ chối khi đọc cũng có nhật ký.
        foreach (var path in new[] { "users", "roles", "permissions", $"users/{Guid.NewGuid()}", $"branches/{lab.A}/edit-version" })
        {
            long last = await lab.LastAudit();
            await lab.Sql.Abort("AspNetUserRoles", ct => Send(outsider, "GET", path, null, ct));
            await lab.DeniedOnce(last, "GET", path, 403, "forbidden", path);
        }
    }

    [Fact]
    public async Task Tc04cFailedSuccessAuditRollsBackEverything()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        await lab.App.WithDatabase(db => db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER RejectSuccess BEFORE INSERT ON AuditLogs WHEN NEW.Status < 300
            BEGIN SELECT RAISE(ABORT, 'test'); END;
            """));
        var commands = await Commands(lab);
        foreach (var command in commands)
            await lab.Deny(command.Action, admin, command.Method, command.Path, command.Body, 500, "server_error");
        await lab.App.WithDatabase(db => db.Database.ExecuteSqlRawAsync("DROP TRIGGER RejectSuccess"));
        // Version giữ nguyên nên gửi lại đúng thân cũ thành công. Bỏ lệnh ma trận vì lệnh đổi tên vừa đổi version.
        foreach (var command in commands.Where(c => c.Action != "role.permissions.updated"))
            await Ok(admin, command.Method, command.Path, command.Body, command.Status);
    }

    [Theory]
    [InlineData("R1")]
    [InlineData("R2a")]
    [InlineData("R2b")]
    [InlineData("R3")]
    [InlineData("R7a")]
    [InlineData("R7b")]
    public async Task InterleavedWriteMakesFirstCommandConflict(string name)
    {
        await using var lab = await Start(trial);
        string top = await lab.RoleId("DemoGlobalAdmin");
        await lab.User("g2", null, (top, Scope.Global, []));
        using var first = await lab.App.SignIn("admin");
        using var other = await lab.App.SignIn("g2");
        string role = await lab.Role("Reader", [Read]), user = await lab.User("ua", lab.A);
        Guid version = await lab.RoleVersion(role);
        object Matrix(params string[] keys) => new { permissionKeys = keys, version };
        object Name(string text) => new { displayName = text, version };
        object Account(string userName) => new { userName, managementBranchId = lab.A, initialPassword = trial.Password, confirmPassword = trial.Password };
        var branch = (await Ok(first, "GET", $"branches/{lab.A}/edit-version")).Version;
        var (method, path, mine, theirs, status, code) = name switch
        {
            "R1" => ("PUT", $"users/{user}/roles", await lab.Grants(user, Grant(role, "Global")), await lab.Grants(user, Grant(role, "Branch", lab.B)), 204, "version_conflict"),
            "R2a" => ("PUT", $"roles/{role}/permissions", Matrix(), Matrix(Read, Edit), 204, "version_conflict"),
            "R2b" => ("PUT", $"roles/{role}/permissions", Matrix(), Name("Chèn"), 204, "version_conflict"),
            "R3" => ("POST", $"branches/{lab.A}/rename", (object)new { name = "Của tôi", version = branch }, new { name = "Chèn", version = branch }, 204, "version_conflict"),
            "R7a" => ("POST", "users", Account("Trung.Ten"), Account("trung.ten"), 201, "user_name_taken"),
            _ => ("POST", "roles", new { code = "TRUNG", displayName = "a" }, new { code = "trung", displayName = "b" }, 201, "role_code_taken")
        };
        string inserted = "";
        long last = await lab.LastAudit();
        lab.Gate.Once(async () =>
        {
            await Ok(other, method, name == "R2b" ? $"roles/{role}" : path, theirs, status);
            inserted = await lab.Snapshot();
        });
        await Fail(first, method, path, mine, 409, code);
        Assert.True(lab.Gate.Fired);
        Assert.Equal(inserted, await lab.Snapshot());
        Assert.Equal([status, 409], (await lab.Audits(last)).Select(e => e.Status));
    }

    [Theory]
    [InlineData("R4", 403, "forbidden")]
    [InlineData("R5", 403, "forbidden")]
    [InlineData("R6", 401, "session_invalid")]
    public async Task AuthorityIsCheckedAgainInsideTransaction(string name, int status, string code)
    {
        await using var lab = await Start(trial);
        string top = await lab.RoleId("DemoGlobalAdmin"), root = await lab.UserId("demo.admin");
        string second = await lab.User("g2", null, (top, Scope.Global, [])), user = await lab.User("ua", lab.A), role = await lab.Role("Reader", [Read]);
        string granter = await lab.Role("Granter", ["grant.read", "grant.update"], [Read]);
        string actor = await lab.User("p", null, (granter, Scope.Global, []));
        using var admin = await lab.App.SignIn("admin");
        using var other = await lab.App.SignIn("g2");
        using var limited = await lab.App.SignIn("p");
        var (client, path, body) = name == "R5" ? (admin, $"users/{second}/roles", await lab.Grants(second))
            : (limited, $"users/{user}/roles", await lab.Grants(user, Grant(role, "Branch", lab.A)));
        var insert = name switch
        {
            "R4" => (other, "PUT", $"users/{actor}/roles", (object?)await lab.Grants(actor)),
            "R5" => (other, "PUT", $"users/{root}/roles", await lab.Grants(root)),
            _ => (limited, "POST", "auth/logout", null)
        };
        string inserted = "";
        lab.Gate.Once(async () =>
        {
            await Ok(insert.Item1, insert.Item2, insert.Item3, insert.Item4, 204);
            inserted = await lab.Snapshot();
        });
        await Fail(client, "PUT", path, body, status, code);
        Assert.True(lab.Gate.Fired);
        Assert.Equal(inserted, await lab.Snapshot());
        var denied = (await lab.Audits(0))[^1];
        Assert.Equal(("grant.update.denied", status, code), (denied.Action, denied.Status, denied.Summary));
        if (name == "R5") Assert.Equal([second], await lab.Read(db => db.UserRoles.Where(x => x.RoleId == top).Select(x => x.UserId).ToListAsync()));
    }

    [Fact]
    public async Task R8FailedLoginKeepsNewGrantsVersion()
    {
        await using var lab = await Start(trial);
        string user = await lab.User("ua", lab.A), role = await lab.Role("Reader", [Read]);
        using var admin = await lab.App.SignIn("admin");
        using var guest = lab.Guest();
        Guid old = await lab.GrantsVersion(user), saved = default;
        var body = await lab.Grants(user, Grant(role, "Branch", lab.A));
        lab.Passwords.Once((_, _, _) => Task.Run(async () =>
        {
            await Ok(admin, "PUT", $"users/{user}/roles", body, 204);
            saved = await lab.GrantsVersion(user);
        }).GetAwaiter().GetResult());
        await Fail(guest, "POST", "auth/login", new { userName = "demo.ua", password = Secret() }, 401, "session_invalid");
        Assert.NotEqual(old, saved);
        await lab.App.WithDatabase(async db =>
        {
            var account = await db.Users.SingleAsync(u => u.Id == user);
            Assert.Equal((saved, 1), (account.GrantsVersion, account.AccessFailedCount));
        });
        // Đăng nhập sai không làm người đang sửa quyền bị 409.
        await Ok(admin, "PUT", $"users/{user}/roles", new { version = saved, grants = Array.Empty<object>() }, 204);
    }

    [Fact]
    public async Task Tc03a04eUpgradeFromTrackingFieldsKeepsDataAndScopeMatrix()
    {
        // DB dừng ở TrackingFields với đủ tám tài khoản, một vai trò không có phạm vi và một phiên cũ.
        await using (var db = new ElmsDb(new DbContextOptionsBuilder<ElmsDb>().UseSqlite(Database.Connection(trial.FileName)).Options))
        {
            await db.GetService<IMigrator>().MigrateAsync("TrackingFields");
            Guid a = Guid.NewGuid(), b = Guid.NewGuid();
            const string stamp = "'2026-12-28 00:00:00','x','2026-12-28 00:00:00','x','00000000-0000-0000-0000-000000000000'";
            const string fields = "CreatedAtUtc,CreatedBy,UpdatedAtUtc,UpdatedBy,Version";
            async Task Sql(string sql, params object[] args) => await db.Database.ExecuteSqlRawAsync(sql, args);
            foreach (var (id, code) in new[] { (a, "DEMO-A"), (b, "DEMO-B") })
                await Sql($"INSERT INTO Branches (Id,Code,Name,{fields}) VALUES ({{0}},{{1}},{{1}},{stamp})", id, code);
            foreach (var (role, scope) in new[] { ("GlobalReader", 1), ("BranchReaderA", 2), ("BranchReaderB", 2), ("Technician", 3), ("Customer", 4), ("Scopeless", 0) })
            {
                await Sql($"INSERT INTO AspNetRoles (Id,Scope,Name,NormalizedName,{fields}) VALUES ({{0}},{{1}},{{0}},{{2}},{stamp})", role, scope, role.ToUpperInvariant());
                if (scope is 0 or 1 or 2) await Sql("INSERT INTO AspNetRoleClaims (RoleId,ClaimType,ClaimValue) VALUES ({0},'permission','branch.read')", role);
            }
            string hash = new PasswordHasher<Account>().HashPassword(new Account(), trial.Password);
            foreach (var (name, roles) in new (string, string[])[] { ("global", ["GlobalReader"]), ("a", ["BranchReaderA"]), ("ab", ["BranchReaderA", "BranchReaderB"]),
                ("empty", ["BranchReaderA"]), ("assigned", ["Technician"]), ("customer", ["Customer"]), ("locked", ["GlobalReader"]), ("inactive", ["GlobalReader"]), ("none", ["Scopeless"]) })
            {
                await Sql("INSERT INTO AspNetUsers (Id,Working,UserName,NormalizedUserName,PasswordHash,SecurityStamp,ConcurrencyStamp,EmailConfirmed,PhoneNumberConfirmed,"
                    + $"TwoFactorEnabled,LockoutEnabled,AccessFailedCount,LockoutEnd,{fields}) VALUES ({{0}},{{1}},{{2}},{{3}},{{4}},'S','C',0,0,0,1,0,{{5}},{stamp})",
                    name, name != "inactive", "demo." + name, "DEMO." + name.ToUpperInvariant(), hash, name == "locked" ? "9999-12-31 23:59:59+00:00" : null!);
                foreach (var role in roles)
                {
                    await Sql("INSERT INTO AspNetUserRoles (UserId,RoleId) VALUES ({0},{1})", name, role);
                    if (role.StartsWith("BranchReader") && name != "empty")
                        await Sql($"INSERT INTO Assignments (UserId,RoleId,BranchId,{fields}) VALUES ({{0}},{{1}},{{2}},{stamp})", name, role, role.EndsWith('A') ? a : b);
                }
            }
            await Sql($"INSERT INTO Sessions (Id,UserId,ExpiresAtUtc,{fields}) VALUES ({{0}},'a','2026-12-28 00:00:00',{stamp})", Guid.NewGuid());
            await Sql("INSERT INTO AuditLogs (Action,Status,OccurredAtUtc,TraceId,Resource) VALUES ('Login',200,'2026-12-28 00:00:00','t','Account')");
        }
        async Task<Dictionary<string, long>> Counts()
        {
            await using var connection = new SqliteConnection(Database.Connection(trial.FileName));
            await connection.OpenAsync();
            var counts = new Dictionary<string, long>();
            foreach (var table in new[] { "AspNetUsers", "AspNetRoles", "AspNetUserRoles", "AspNetRoleClaims", "Assignments", "Sessions", "AuditLogs", "Branches" })
            {
                using var command = connection.CreateCommand();
                command.CommandText = $"SELECT count(*) FROM {table}";
                counts[table] = (long)(await command.ExecuteScalarAsync())!;
            }
            return counts;
        }
        var before = await Counts();
        Assert.Equal((9, 10), (before["AspNetUsers"], before["AspNetUserRoles"]));
        for (int run = 0; run < 2; run++)
        {
            await using var app = new ApiFactory(trial);
            await app.WithDatabase(async db =>
            {
                Assert.Empty(await db.Database.GetPendingMigrationsAsync());
                Assert.Equal(9, await db.MembershipScopes.CountAsync(s => EF.Property<string>(s, "CreatedBy") == "migration"));
                Assert.Equal(9, await db.MembershipScopes.CountAsync());
                Assert.False(await db.Roles.AnyAsync(r => r.DisplayName != r.Name));
                Assert.Empty(await db.Database.SqlQueryRaw<string>("SELECT \"table\" AS Value FROM pragma_foreign_key_check").ToListAsync());
                Assert.Equal("ok", (await db.Database.SqlQueryRaw<string>("SELECT integrity_check AS Value FROM pragma_integrity_check").ToListAsync()).Single());
                await Assert.ThrowsAsync<SqliteException>(() => db.Database.ExecuteSqlRawAsync("UPDATE AspNetUsers SET ManagementBranchId = 'x' WHERE Id = 'a'"));
            });
            if (run == 0) Assert.Equal(before, await Counts());
            // Sáu dòng tài liệu 22.
            var ids = new Dictionary<string, Guid>();
            await app.WithDatabase(async db => ids = await db.Branches.ToDictionaryAsync(x => x.Code, x => x.Id));
            using var guest = app.CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/") });
            await Fail(guest, "GET", "branches", null, 401, "session_invalid");
            foreach (var (name, codes, detailA, detailB) in new (string, string[]?, int, int)[] { ("global", ["DEMO-A", "DEMO-B"], 200, 200), ("a", ["DEMO-A"], 200, 404),
                ("ab", ["DEMO-A", "DEMO-B"], 200, 200), ("empty", [], 404, 404), ("assigned", null, 403, 403), ("customer", null, 403, 403), ("none", null, 403, 403) })
            {
                using var client = await app.SignIn(name);
                var list = await Send(client, "GET", "branches");
                Assert.Equal(codes is null ? 403 : 200, list.Status);
                if (codes is not null) Assert.Equal(codes, list.Body.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
                Assert.Equal(detailA, (await Send(client, "GET", $"branches/{ids["DEMO-A"]}")).Status);
                Assert.Equal(detailB, (await Send(client, "GET", $"branches/{ids["DEMO-B"]}")).Status);
            }
        }
    }

    [Fact]
    public async Task AdminSeedIsOptInAndNeverRestoresRevokedRights()
    {
        await using (var lab = await Start(trial))
        {
            string admin = await lab.UserId("demo.admin.a"), role = await lab.RoleId("DemoBranchAdmin");
            Assert.Equal(10, await lab.Read(db => db.Users.CountAsync()));
            Assert.Equal(lab.A, await lab.Read(db => db.Users.Where(u => u.Id == admin).Select(u => u.ManagementBranchId!.Value).SingleAsync()));
            Assert.Equal(1, await lab.Read(db => db.Users.CountAsync(u => u.ManagementBranchId != null)));
            Assert.Equal((11, 2), (await lab.Read(db => db.DelegablePermissions.CountAsync(d => d.RoleId != role)), await lab.Read(db => db.DelegablePermissions.CountAsync(d => d.RoleId == role))));
            await lab.App.WithDatabase(async db =>
            {
                await db.RoleClaims.Where(c => c.RoleId == role && c.ClaimValue == "user.create").ExecuteDeleteAsync();
                await db.UserRoles.Where(x => x.UserId == admin).ExecuteDeleteAsync();
            });
        }
        await using (var again = await Start(trial))
        {
            string admin = await again.UserId("demo.admin.a"), role = await again.RoleId("DemoBranchAdmin");
            Assert.Equal(4, await again.Read(db => db.RoleClaims.CountAsync(c => c.RoleId == role)));
            Assert.False(await again.Read(db => db.UserRoles.AnyAsync(x => x.UserId == admin)));
        }
        using var empty = new Trial();
        await using (var production = new ApiFactory(empty, "Production", admin: true))
            await production.WithDatabase(async db => Assert.False(await db.Users.AnyAsync()));
        await using var wrong = new ApiFactory(empty, admin: true, demo: false);
        Assert.Contains("ELMS_SEED_ADMIN_DEMO", Assert.ThrowsAny<InvalidOperationException>(() => wrong.CreateClient()).Message);
    }

    // Bất biến 3A.2 trên hàm thuần: không cấp được phần nào vượt quyền ủy nhiệm và quyền cấp.
    [Fact]
    public void AssignableCoverageNeverExceedsDelegationOrGrantScope()
    {
        Guid a = Guid.NewGuid(), b = Guid.NewGuid(), c = Guid.NewGuid();
        RoleRights granter = new("1", "g", "g", ["grant.update", "role.read"], []), left = new("2", "l", "l", [], [Read]), right = new("3", "r", "r", [], [Edit]);
        var me = new Authority([new(granter, Scope.Branch, [a, b]), new(left, Scope.Branch, [b, c]), new(right, Scope.Global, [])]);
        RoleRights reader = new("4", "x", "x", [Read], []), editor = new("5", "y", "y", [Edit], []), hidden = new("6", "z", "z", [], ["user.read"]);
        Assert.Equal([b], me.Assignable(reader).Branches);
        Assert.Equal(new[] { a, b }.ToHashSet(), me.Assignable(editor).Branches);
        Assert.Empty(me.Assignable(hidden).Branches);
        Assert.False(me.Controls(reader, Scope.Branch, [a]) || me.Controls(reader, Scope.Branch, []) || me.Controls(editor, Scope.Global, []));
        Assert.True(me.Controls(reader, Scope.Branch, [b]));
        Assert.False(me.Allowed("role.read") || me.Allowed(Edit) || me.IsRoot);
        Assert.False(new Authority([new(granter, Scope.Assigned, [])]).Allowed("grant.update"));
    }
}
