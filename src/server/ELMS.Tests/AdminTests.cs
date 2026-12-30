using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Elms.Application;
using Elms.Domain;
using Microsoft.EntityFrameworkCore;
using static Elms.Tests.AdminLab;

namespace Elms.Tests;

// ELMS-010C.1. Mã ca theo tài liệu 24 mục 3A.12 và bảng 3A.2.
public sealed class AdminTests : IDisposable
{
    private const string Read = "branch.read", Edit = "branch.update";
    private readonly Trial trial = new();
    public void Dispose() => trial.Dispose();

    private static string[] Names(Reply reply, string field) =>
        reply.Body.GetProperty("items").EnumerateArray().Select(i => i.GetProperty(field).GetString()!).ToArray();
    private static string[] Keys(JsonElement item, string field) =>
        item.GetProperty(field).EnumerateArray().Select(i => i.GetString()!).ToArray();
    private object NewUser(string name, Guid? branch) =>
        new { userName = name, managementBranchId = branch, initialPassword = trial.Password, confirmPassword = trial.Password };

    [Fact]
    public async Task Tc01a01dUsersAndRolesSurviveRestartAndStartWithoutAccess()
    {
        string user, role;
        await using (var lab = await Start(trial))
        {
            using var admin = await lab.App.SignIn("admin");
            var created = await Ok(admin, "POST", "users", NewUser(" demo.nv1 ", lab.A), 201);
            user = created.Id;
            Assert.Equal($"/api/v1/users/{user}", created.Location);
            Assert.Equal(["id", "userName", "working", "managementBranchId"], created.Body.EnumerateObject().Select(p => p.Name));
            Assert.Equal("demo.nv1", created.Body.GetProperty("userName").GetString());
            await Ok(admin, "POST", "users", NewUser("demo.nv2", lab.B), 201);
            Assert.Equal(JsonValueKind.Null, (await Ok(admin, "POST", "users", NewUser("demo.nv3", null), 201)).Body.GetProperty("managementBranchId").ValueKind);

            var list = await Ok(admin, "GET", "users?search=DEMO.NV&pageSize=2");
            Assert.Equal(["demo.nv1", "demo.nv2"], Names(list, "userName"));
            Assert.Equal((3, 2), (list.Body.GetProperty("totalCount").GetInt32(), list.Body.GetProperty("totalPages").GetInt32()));
            Assert.Equal(["demo.nv3"], Names(await Ok(admin, "GET", "users?search=demo.nv&pageSize=2&page=2"), "userName"));
            Assert.Equal(["demo.nv3", "demo.nv2", "demo.nv1"], Names(await Ok(admin, "GET", "users?search=demo.nv&sort=-userName"), "userName"));
            Assert.Equal(["demo.admin.a", "demo.nv1"], Names(await Ok(admin, "GET", $"users?branchId={lab.A}"), "userName"));
            Assert.Equal(["demo.inactive"], Names(await Ok(admin, "GET", "users?working=false"), "userName"));
            Assert.Empty(Names(await Ok(admin, "GET", $"users?branchId={Guid.NewGuid()}"), "userName"));
            Assert.Equal(created.Raw, (await Ok(admin, "GET", $"users/{user}")).Raw);
            foreach (var bad in new[] { "page=0", "page=x", "pageSize=101", "sort=working", "working=1", "branchId=x", "lạ=1",
                "sort=userName&sort=userName", "search=" + new string('x', 257) })
                await Fail(admin, "GET", "users?" + bad, null, 400, "invalid_request");

            var made = await Ok(admin, "POST", "roles", new { code = " BranchEditor ", displayName = " Sửa chi nhánh " }, 201);
            role = made.Id;
            Assert.Equal($"/api/v1/roles/{role}", made.Location);
            Assert.Equal(("BranchEditor", "Sửa chi nhánh"), (made.Body.GetProperty("code").GetString(), made.Body.GetProperty("displayName").GetString()));
            Assert.Equal(made.Raw, (await Ok(admin, "GET", $"roles/{role}")).Raw);
            Assert.Equal(["BranchEditor"], Names(await Ok(admin, "GET", "roles?code=brancheditor"), "code"));
            Assert.Equal(["BranchEditor"], Names(await Ok(admin, "GET", "roles?search=" + Uri.EscapeDataString("SỬA CHI")), "code"));
            var codes = Names(await Ok(admin, "GET", "roles"), "code");
            Assert.Equal(codes.Order(StringComparer.OrdinalIgnoreCase), codes);
            Assert.Equal(codes.Reverse(), Names(await Ok(admin, "GET", "roles?sort=-code"), "code"));
            foreach (var bad in new[] { "sort=name", "branchId=" + lab.A, "page=-1" })
                await Fail(admin, "GET", "roles?" + bad, null, 400, "invalid_request");
            await Ok(admin, "PUT", $"roles/{role}", new { displayName = "Biên tập", version = made.Version }, 204);
            await Fail(admin, "PUT", $"roles/{role}", new { displayName = "Khác", version = made.Version }, 409, "version_conflict");

            // Tài khoản mới đăng nhập được ngay, chưa có quyền nào.
            using var fresh = await lab.App.SignIn("nv1");
            var me = (await Ok(fresh, "GET", "users/me")).Body;
            Assert.Empty(me.GetProperty("access").EnumerateArray());
            Assert.Empty(me.GetProperty("roles").EnumerateArray());
            await Fail(fresh, "GET", "branches", null, 403, "forbidden");
        }
        await using var restarted = await Start(trial);
        using var again = await restarted.App.SignIn("admin");
        Assert.Equal("demo.nv1", (await Ok(again, "GET", $"users/{user}")).Body.GetProperty("userName").GetString());
        Assert.Equal("Biên tập", (await Ok(again, "GET", $"roles/{role}")).Body.GetProperty("displayName").GetString());
        using var kept = await restarted.App.SignIn("nv1");
        await Ok(kept, "GET", "users/me");
    }

    [Fact]
    public async Task Tc01bUserValidationAndDuplicates()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        object Body(string? name, string? first, string? second) =>
            new { userName = name, managementBranchId = lab.A, initialPassword = first, confirmPassword = second };
        string p = trial.Password, longest = p.PadRight(1024, 'x');
        await Ok(admin, "POST", "users", NewUser("u", lab.A), 201);
        await Ok(admin, "POST", "users", NewUser(new string('n', 128), lab.A), 201);
        await Ok(admin, "POST", "users", Body("max", longest, longest), 201);
        foreach (var bad in new[] { null, "", "  ", new string('n', 129), "có dấu", "a b", "a/b", "a\nb" })
            await lab.Deny("tên " + bad, admin, "POST", "users", Body(bad, p, p), 400, "user_name_invalid");
        await lab.Deny("trùng", admin, "POST", "users", NewUser("DEMO.Global", lab.A), 409, "user_name_taken");
        await lab.Deny("thiếu mật khẩu", admin, "POST", "users", Body("x1", p, null), 400, "password_required");
        await lab.Deny("mật khẩu dài", admin, "POST", "users", Body("x1", longest + "x", longest + "x"), 400, "password_too_long");
        await lab.Deny("mật khẩu lệch", admin, "POST", "users", Body("x1", p, p + " "), 400, "password_mismatch");
        await lab.Deny("mật khẩu yếu", admin, "POST", "users", Body("x1", "abcdef", "abcdef"), 400, "password_policy");
        await lab.Deny("thiếu chi nhánh", admin, "POST", "users", new { userName = "x1", initialPassword = p, confirmPassword = p }, 400, "invalid_request");
        await lab.Deny("chi nhánh lạ", admin, "POST", "users", NewUser("x1", Guid.NewGuid()), 400, "branch_unknown");
        await lab.Deny("thừa trường", admin, "POST", "users",
            new { userName = "x1", managementBranchId = lab.A, initialPassword = p, confirmPassword = p, working = false }, 400, "invalid_request");
        await lab.Deny("sai kiểu nội dung", admin, "POST", "users", new StringContent("{}", Encoding.UTF8, "text/plain"), 415, "invalid_request");

        using var branch = await lab.App.SignIn("admin.a");
        await Ok(branch, "POST", "users", NewUser("tai.a", lab.A), 201);
        foreach (var outside in new Guid?[] { null, lab.B, Guid.NewGuid() })
            await lab.Deny("ngoài phạm vi", branch, "POST", "users", NewUser("x1", outside), 403, "branch_out_of_scope");
    }

    [Fact]
    public async Task Tc01bRoleAndNameValidationAndDuplicates()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        await Ok(admin, "POST", "roles", new { code = "r", displayName = "x" }, 201);
        var role = await Ok(admin, "POST", "roles", new { code = new string('c', 64), displayName = new string('ă', 150) }, 201);
        foreach (var bad in new[] { null, "", " ", new string('c', 65), "a b", "mã", "a@b" })
            await lab.Deny("mã " + bad, admin, "POST", "roles", new { code = bad, displayName = "x" }, 400, "role_code_invalid");
        foreach (var bad in new[] { null, " ", new string('n', 151), "a\u0007b" })
        {
            await lab.Deny("tên tạo", admin, "POST", "roles", new { code = "ok", displayName = bad }, 400, "display_name_invalid");
            await lab.Deny("tên sửa", admin, "PUT", $"roles/{role.Id}", new { displayName = bad, version = role.Version }, 400, "display_name_invalid");
            await lab.Deny("tên chi nhánh", admin, "POST", $"branches/{lab.A}/rename", new { name = bad, version = Guid.Empty }, 400, "name_invalid");
        }
        await lab.Deny("trùng mã", admin, "POST", "roles", new { code = "GLOBALreader", displayName = "x" }, 409, "role_code_taken");
        await lab.Deny("thiếu version", admin, "PUT", $"roles/{role.Id}", new { displayName = "x" }, 400, "invalid_request");
        await lab.Deny("sửa mã", admin, "PUT", $"roles/{role.Id}", new { code = "x", displayName = "x", version = role.Version }, 400, "invalid_request");
        // Gửi giống hiện trạng: không ghi, không đổi version, không có nhật ký.
        string before = await lab.Snapshot();
        long last = await lab.LastAudit();
        await Ok(admin, "PUT", $"roles/{role.Id}", new { displayName = new string('ă', 150), version = role.Version }, 204);
        Assert.Equal(before, await lab.Snapshot());
        Assert.Empty(await lab.Audits(last));
    }

    [Fact]
    public async Task Tc01cDirectoryIsScopedAndRegressionAccountsAreDenied()
    {
        await using var lab = await Start(trial);
        string a = await lab.User("ua", lab.A), b = await lab.User("ub", lab.B);
        using (var branch = await lab.App.SignIn("admin.a"))
        {
            var list = await Ok(branch, "GET", "users");
            Assert.Equal(["demo.admin.a", "demo.ua"], Names(list, "userName"));
            Assert.Equal(2, list.Body.GetProperty("totalCount").GetInt32());
            Assert.Equal(0, (await Ok(branch, "GET", "users?search=demo.ub")).Body.GetProperty("totalCount").GetInt32());
            Assert.Equal((await Ok(branch, "GET", $"users?branchId={Guid.NewGuid()}")).Raw, (await Ok(branch, "GET", $"users?branchId={lab.B}")).Raw);
            await Ok(branch, "GET", $"users/{a}");
            await Fail(branch, "GET", $"users/{b}", null, 404, "not_found");
            Assert.Equal(11, (await Ok(branch, "GET", "permissions")).Body.GetProperty("items").GetArrayLength());
        }
        string role = await lab.RoleId("GlobalReader");
        (string Method, string Path, object? Body)[] calls =
        [
            ("GET", "users", null), ("GET", $"users/{a}", null), ("POST", "users", NewUser("x1", lab.A)), ("GET", $"users/{a}/roles", null),
            ("PUT", $"users/{a}/roles", new { version = Guid.Empty, grants = Array.Empty<object>() }), ("GET", "roles", null), ("GET", $"roles/{role}", null),
            ("POST", "roles", new { code = "x", displayName = "x" }), ("PUT", $"roles/{role}", new { displayName = "x", version = Guid.Empty }),
            ("GET", "permissions", null), ("GET", $"roles/{role}/permissions", null),
            ("PUT", $"roles/{role}/permissions", new { permissionKeys = Array.Empty<string>(), version = Guid.Empty }),
            ("GET", $"branches/{lab.A}/edit-version", null), ("POST", $"branches/{lab.A}/rename", new { name = "x", version = Guid.Empty })
        ];
        using var guest = lab.Guest();
        foreach (var (method, path, body) in calls) await lab.Deny("không phiên " + path, guest, method, path, body, 401, "session_invalid");
        foreach (var name in new[] { "global", "a", "ab", "empty", "assigned", "customer" })
        {
            using var client = await lab.App.SignIn(name);
            foreach (var (method, path, body) in calls) await lab.Deny($"{name} {path}", client, method, path, body, 403, "forbidden");
            // Quyền xét trước hình thức và tham số.
            await lab.Deny(name, client, "GET", "users?page=x", null, 403, "forbidden");
        }
        foreach (var name in new[] { "locked", "inactive" })
            Assert.Equal(401, (await Send(guest, "POST", "auth/login", new { userName = "demo." + name, password = trial.Password })).Status);
    }

    [Fact]
    public async Task Tc02aGrantChainAppliesToExistingSession()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        string user = await lab.User("ua", lab.A);
        using var old = await lab.App.SignIn("ua");
        string reader = (await Ok(admin, "POST", "roles", new { code = "Reader", displayName = "Đọc" }, 201)).Id;
        string editor = (await Ok(admin, "POST", "roles", new { code = "Editor", displayName = "Sửa" }, 201)).Id;
        foreach (var (role, key) in new[] { (reader, Read), (editor, Edit) })
            await Ok(admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { key }, version = await lab.RoleVersion(role) }, 204);
        async Task Save(params object[] grants) => await Ok(admin, "PUT", $"users/{user}/roles", await lab.Grants(user, grants), 204);

        await Fail(old, "GET", "branches", null, 403, "forbidden");
        await Save(Grant(reader, "Branch", lab.A), Grant(editor, "Branch", lab.B)); // C01
        Assert.Equal(["DEMO-A"], Names(await Ok(old, "GET", "branches"), "code"));
        await Fail(old, "GET", $"branches/{lab.A}/edit-version", null, 404, "not_found");
        await Fail(old, "POST", $"branches/{lab.A}/rename", new { name = "x", version = Guid.Empty }, 404, "not_found");
        var version = await Ok(old, "GET", $"branches/{lab.B}/edit-version");
        Assert.Equal(["version"], version.Body.EnumerateObject().Select(p => p.Name));
        await Ok(old, "POST", $"branches/{lab.B}/rename", new { name = " Chi nhánh Bắc ", version = version.Version }, 204);
        await Fail(old, "POST", $"branches/{lab.B}/rename", new { name = "Khác", version = version.Version }, 409, "version_conflict");
        await Fail(old, "GET", $"branches/{lab.B}", null, 404, "not_found");
        var access = (await Ok(old, "GET", "users/me")).Body.GetProperty("access").EnumerateArray()
            .Select(x => (x.GetProperty("permission").GetString(), x.GetProperty("scope").GetString(), x.GetProperty("branchIds")[0].GetGuid()));
        Assert.Equal([(Read, "Branch", lab.A), (Edit, "Branch", lab.B)], access);

        await Save(Grant(reader, "Branch", lab.A, lab.B), Grant(editor, "Branch", lab.B));
        var both = await Ok(old, "GET", "branches");
        Assert.Equal(["DEMO-A", "DEMO-B"], Names(both, "code"));
        Assert.Contains("Chi nhánh Bắc", Names(both, "name"));
        await Save(Grant(reader, "Branch", lab.A), Grant(editor, "Branch", lab.B));
        Assert.Equal(["DEMO-A"], Names(await Ok(old, "GET", "branches"), "code"));
        await Save(Grant(editor, "Branch", lab.B));
        await Fail(old, "GET", "branches", null, 403, "forbidden");
        Assert.Equal(lab.B, (await Ok(old, "GET", $"branches/{lab.B}/edit-version")).Status == 200 ? lab.B : default);
    }

    [Fact]
    public async Task Tc02bMatrixRoundTripTakesEffectImmediately()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        string role = await lab.Role("Mixed");
        await lab.User("ua", null, (role, Scope.Global, []));
        using var user = await lab.App.SignIn("ua");
        var empty = await Ok(admin, "GET", $"roles/{role}/permissions");
        Assert.Empty(Keys(empty.Body, "permissionKeys"));
        Assert.Equal(11, Keys(empty.Body, "delegableKeys").Length);
        Assert.True(empty.Body.GetProperty("editable").GetBoolean());
        await Ok(admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Edit, Read }, version = empty.Version }, 204);
        var saved = await Ok(admin, "GET", $"roles/{role}/permissions");
        Assert.Equal([Read, Edit], Keys(saved.Body, "permissionKeys"));
        Assert.NotEqual(empty.Version, saved.Version);
        Assert.Equal(saved.Version, (await Ok(admin, "GET", $"roles/{role}")).Version);
        Assert.Equal(2, Names(await Ok(user, "GET", "branches"), "code").Length);
        // Lưu giống hiện trạng không đổi version và không ghi nhật ký.
        long last = await lab.LastAudit();
        await Ok(admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Read, Edit }, version = saved.Version }, 204);
        Assert.Equal(saved.Version, await lab.RoleVersion(role));
        Assert.Empty(await lab.Audits(last));
        await Ok(admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Edit }, version = saved.Version }, 204);
        await Fail(user, "GET", "branches", null, 403, "forbidden");
        await Ok(user, "GET", $"branches/{lab.B}/edit-version");
        foreach (var (keys, code) in new (string?[]?, string)[] { (null, "invalid_request"), ([null], "invalid_request"),
            (["customer.read"], "permission_unknown"), ([Read, Read], "duplicate_item") })
            await lab.Deny(code, admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = keys, version = await lab.RoleVersion(role) }, 400, code);
        await lab.Deny("version cũ", admin, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Read }, version = saved.Version }, 409, "version_conflict");
    }

    [Fact]
    public async Task Tc03bBranchAdministratorCases()
    {
        await using var lab = await Start(trial);
        string reader = await lab.Role("Reader", [Read]), editor = await lab.Role("Editor", [Edit]), blank = await lab.Role("Blank");
        string own = await lab.UserId("demo.admin.a"), super = await lab.RoleId("DemoBranchAdmin");
        string user = await lab.User("ua", lab.A), other = await lab.User("ub", lab.B), none = await lab.User("un", null);
        string mixed = await lab.User("um", lab.A, (reader, Scope.Branch, [lab.A]), (editor, Scope.Branch, [lab.B]));
        string odd = await lab.User("ue", lab.A, (reader, Scope.Branch, []));
        using var ba = await lab.App.SignIn("admin.a");
        async Task Allow(params object[] grants) => await Ok(ba, "PUT", $"users/{user}/roles", await lab.Grants(user, grants), 204);
        async Task Deny(string label, string target, int status, string code, params object[] grants) =>
            await lab.Deny(label, ba, "PUT", $"users/{target}/roles", await lab.Grants(target, grants), status, code);

        await Allow(Grant(reader, "Branch", lab.A)); // C02
        await Allow(Grant(editor, "Branch", lab.A)); // C03
        await Allow(Grant(blank, "Branch", lab.A)); // C07
        await Deny("C04", user, 403, "grant_exceeds_authority", Grant(reader, "Branch", lab.B));
        await Deny("C04", user, 403, "grant_exceeds_authority", Grant(reader, "Branch", lab.A, lab.B));
        foreach (var scope in new[] { "Global", "Assigned", "Customer" })
        {
            await Deny("C05", user, 403, "grant_exceeds_authority", Grant(reader, scope));
            await Deny("C08", user, 403, "grant_exceeds_authority", Grant(blank, scope));
        }
        await Deny("C06", user, 403, "grant_exceeds_authority", Grant(super, "Branch", lab.A));
        await Deny("C09", user, 403, "grant_exceeds_authority", Grant(reader, "Branch", Guid.NewGuid()));
        await Deny("C09", user, 403, "grant_exceeds_authority", Grant(Guid.NewGuid().ToString(), "Branch", lab.A));
        await Deny("C11", mixed, 403, "target_exceeds_authority");
        await Deny("tập rỗng đòi toàn cục", odd, 403, "target_exceeds_authority");
        await Deny("C13", own, 403, "self_grant");
        await Deny("C12", other, 404, "not_found");
        await Deny("C12", none, 404, "not_found");
        await lab.Deny("C12", ba, "PUT", $"users/{Guid.NewGuid()}/roles", new { version = Guid.Empty, grants = Array.Empty<object>() }, 404, "not_found");

        // Đọc cùng quy tắc: ẩn phần ngoài phạm vi, nêu lý do khóa biểu mẫu, chỉ gợi ý vai trò cấp được.
        var view = (await Ok(ba, "GET", $"users/{mixed}/roles")).Body;
        Assert.Equal(reader, Assert.Single(view.GetProperty("grants").EnumerateArray()).GetProperty("roleId").GetString());
        Assert.True(view.GetProperty("hiddenGrants").GetBoolean());
        Assert.Equal("target_exceeds_authority", view.GetProperty("editBlockedBy").GetString());
        Assert.Empty(view.GetProperty("assignableRoles").EnumerateArray());
        Assert.Equal("self_grant", (await Ok(ba, "GET", $"users/{own}/roles")).Body.GetProperty("editBlockedBy").GetString());
        view = (await Ok(ba, "GET", $"users/{user}/roles")).Body;
        Assert.True(view.GetProperty("editable").GetBoolean());
        Assert.False(view.GetProperty("hiddenGrants").GetBoolean());
        var roles = view.GetProperty("assignableRoles").EnumerateArray().ToArray();
        Assert.Equal(["Blank", "BranchReaderA", "BranchReaderB", "Customer", "Editor", "GlobalReader", "Reader", "Technician"],
            roles.Select(r => r.GetProperty("code").GetString()));
        Assert.All(roles, r => Assert.Equal((lab.A, "Branch"), (Assert.Single(r.GetProperty("branchIds").EnumerateArray()).GetGuid(), Assert.Single(Keys(r, "scopes")))));

        string anyRole = await lab.RoleId("GlobalReader"); // C15
        foreach (var (method, path, body) in new (string, string, object?)[] { ("GET", "roles", null), ("GET", $"roles/{anyRole}", null),
            ("POST", "roles", new { code = "x", displayName = "x" }), ("PUT", $"roles/{anyRole}", new { displayName = "x", version = Guid.Empty }),
            ("GET", $"roles/{anyRole}/permissions", null), ("PUT", $"roles/{anyRole}/permissions", new { permissionKeys = Array.Empty<string>(), version = Guid.Empty }) })
            await lab.Deny("C15 " + path, ba, method, path, body, 403, "forbidden");
    }

    [Fact]
    public async Task Tc03bGlobalAdministratorCases()
    {
        await using var lab = await Start(trial);
        string reader = await lab.Role("Reader", [Read]), own = await lab.UserId("demo.admin"), top = await lab.RoleId("DemoGlobalAdmin");
        string user = await lab.User("ua", lab.A), second = await lab.User("ug", null, (top, Scope.Global, []));
        using var g = await lab.App.SignIn("admin");
        using var target = await lab.App.SignIn("ua");
        async Task Deny(string label, string id, int status, string code, params object[] grants) =>
            await lab.Deny(label, g, "PUT", $"users/{id}/roles", await lab.Grants(id, grants), status, code);

        await Deny("C10", user, 400, "branch_unknown", Grant(reader, "Branch", Guid.NewGuid()));
        await Deny("C10", user, 400, "role_unknown", Grant(Guid.NewGuid().ToString(), "Branch", lab.A));
        await Deny("C13", own, 403, "self_grant");
        await Deny("C13", own, 403, "self_grant", Grant(top, "Global"), Grant(reader, "Global"));
        await lab.Deny("C14", g, "PUT", $"roles/{top}/permissions", new { permissionKeys = new[] { Read }, version = await lab.RoleVersion(top) }, 403, "self_role");
        Assert.Equal("self_role", (await Ok(g, "GET", $"roles/{top}/permissions")).Body.GetProperty("editBlockedBy").GetString());
        await Deny("C20", user, 400, "branch_required", Grant(reader, "Branch"));
        await Deny("C20", user, 400, "scope_required", new { roleId = reader });
        foreach (var scope in new[] { "Assigned", "Customer" }) // C21
        {
            await Ok(g, "PUT", $"users/{user}/roles", await lab.Grants(user, Grant(reader, scope)), 204);
            await Fail(target, "GET", "branches", null, 403, "forbidden");
            Assert.Empty((await Ok(target, "GET", "users/me")).Body.GetProperty("access").EnumerateArray());
        }
        await Ok(g, "PUT", $"users/{second}/roles", await lab.Grants(second), 204); // C17
        var roles = (await Ok(g, "GET", $"users/{user}/roles")).Body.GetProperty("assignableRoles").EnumerateArray().ToArray();
        Assert.Equal(8, roles.Length);
        Assert.All(roles, r => Assert.Equal((4, JsonValueKind.Null), (Keys(r, "scopes").Length, r.GetProperty("branchIds").ValueKind)));
    }

    [Fact]
    public async Task Tc03bDelegationAndLastAdministratorCases()
    {
        await using var lab = await Start(trial);
        string[] all = Permissions.All.Select(p => p.Key).ToArray();
        string top = await lab.RoleId("DemoGlobalAdmin"), root = await lab.UserId("demo.admin");
        string editor = await lab.Role("Editor", [Edit]), blank = await lab.Role("Blank");
        await lab.User("m", null, (await lab.Role("MatrixOnly", ["permission.read", "permission.update"], all.Where(k => k != Edit).ToArray()), Scope.Global, []));
        await lab.User("p", null, (await lab.Role("Granter", ["grant.read", "grant.update"], all), Scope.Global, []));
        await lab.User("q", null, (await lab.Role("Matrix", ["permission.update"], all), Scope.Global, []));
        await lab.User("b", null, (top, Scope.Branch, [lab.A]));
        using var m = await lab.App.SignIn("m");
        using var p = await lab.App.SignIn("p");
        using var q = await lab.App.SignIn("q");
        using var b = await lab.App.SignIn("b");
        async Task<object> Keys(string role, params string[] keys) => new { permissionKeys = keys, version = await lab.RoleVersion(role) };

        await lab.Deny("C16", m, "PUT", $"roles/{editor}/permissions", await Keys(editor), 403, "role_exceeds_authority");
        await lab.Deny("C16", m, "PUT", $"roles/{blank}/permissions", await Keys(blank, Edit), 403, "role_exceeds_authority");
        Assert.Equal("role_exceeds_authority", (await Ok(m, "GET", $"roles/{editor}/permissions")).Body.GetProperty("editBlockedBy").GetString());
        await Ok(m, "PUT", $"roles/{blank}/permissions", await Keys(blank, Read), 204);
        await lab.Deny("C18", p, "PUT", $"users/{root}/roles", await lab.Grants(root), 409, "last_global_admin");
        await lab.Deny("C19", q, "PUT", $"roles/{top}/permissions", await Keys(top, all.Where(k => k != "grant.update").ToArray()), 409, "last_global_admin");
        // Khóa scopeKind Global không có tác dụng khi cấp theo chi nhánh.
        await lab.Deny("scopeKind", b, "GET", "roles", null, 403, "forbidden");
        await lab.Deny("scopeKind", b, "PUT", $"roles/{blank}/permissions", await Keys(blank), 403, "forbidden");
        await Ok(b, "GET", "permissions"); // Có grant.read theo chi nhánh.
    }

    // Khóa tài khoản như người ngoài làm: đăng nhập sai liên tiếp, không sửa DB.
    private static async Task Lock(AdminLab lab, string id, string name)
    {
        using var guest = lab.Guest();
        for (int i = 0; i < 5; i++)
            await Fail(guest, "POST", "auth/login", new { userName = name, password = Secret() }, 401, "session_invalid");
        Assert.True(await lab.Read(db => db.Users.Where(u => u.Id == id).Select(u => u.LockoutEnd).SingleAsync()) > DateTimeOffset.UtcNow);
    }

    [Theory]
    [InlineData("C18")]
    [InlineData("C19")]
    public async Task Bug009LockedOnlyRootIsStillProtected(string name)
    {
        await using var lab = await Start(trial);
        string[] all = Permissions.All.Select(p => p.Key).ToArray();
        string top = await lab.RoleId("DemoGlobalAdmin"), root = await lab.UserId("demo.admin");
        await lab.User("p", null, (await lab.Role("Limited", [name == "C18" ? "grant.update" : "permission.update", "grant.read"], all), Scope.Global, []));
        // Quản trị gốc đã nghỉ việc không được tính là người thay thế.
        string left = await lab.User("left", null, (top, Scope.Global, []));
        await lab.App.WithDatabase(db => db.Users.Where(u => u.Id == left).ExecuteUpdateAsync(s => s.SetProperty(u => u.Working, false)));
        using var p = await lab.App.SignIn("p");
        await Lock(lab, root, "demo.admin");
        var (path, body) = name == "C18" ? ($"users/{root}/roles", await lab.Grants(root))
            : ($"roles/{top}/permissions", (object)new { permissionKeys = all.Where(k => k != "grant.update"), version = await lab.RoleVersion(top) });
        await lab.Deny(name, p, "PUT", path, body, 409, "last_global_admin");
    }

    [Fact]
    public async Task Bug009OnlyLockedRootOfTwoCanBeRemoved()
    {
        await using var lab = await Start(trial);
        string[] all = Permissions.All.Select(p => p.Key).ToArray();
        string top = await lab.RoleId("DemoGlobalAdmin"), active = await lab.UserId("demo.admin");
        string locked = await lab.User("g2", null, (top, Scope.Global, []));
        await lab.User("p", null, (await lab.Role("Granter", ["grant.read", "grant.update"], all), Scope.Global, []));
        using var p = await lab.App.SignIn("p");
        await Lock(lab, locked, "demo.g2");
        await lab.Deny("gỡ gốc không bị khóa", p, "PUT", $"users/{active}/roles", await lab.Grants(active), 409, "last_global_admin");
        await Ok(p, "PUT", $"users/{locked}/roles", await lab.Grants(locked), 204);
        Assert.Equal([active], await lab.Read(db => db.UserRoles.Where(x => x.RoleId == top).Select(x => x.UserId).ToListAsync()));
    }

    [Fact]
    public async Task Tc03cMissingScopeRowShapesAndLimits()
    {
        await using var lab = await Start(trial);
        string reader = await lab.Role("Reader", [Read]);
        string user = await lab.User("ua", lab.A, (reader, Scope.Branch, [lab.A])), empty = await lab.UserId("demo.empty");
        using var g = await lab.App.SignIn("admin");
        using var target = await lab.App.SignIn("ua");
        await Ok(target, "GET", "branches");
        await lab.App.WithDatabase(db => db.MembershipScopes.Where(s => s.UserId == user).ExecuteDeleteAsync());
        await Fail(target, "GET", "branches", null, 403, "forbidden");
        await Fail(target, "GET", $"branches/{lab.A}", null, 403, "forbidden");
        Assert.Empty((await Ok(target, "GET", "users/me")).Body.GetProperty("access").EnumerateArray());
        Assert.Equal("None", (await Ok(g, "GET", $"users/{user}/roles")).Body.GetProperty("grants")[0].GetProperty("scope").GetString());

        string path = $"users/{user}/roles";
        async Task Deny(string code, params object?[] grants) =>
            await lab.Deny(code, g, "PUT", path, new { version = await lab.GrantsVersion(user), grants }, 400, code);
        await Deny("invalid_request", [null]);
        await Deny("invalid_request", new { scope = "Global" });
        await Deny("invalid_request", new { roleId = reader, scope = "Global", isAdmin = true });
        await Deny("scope_required", new { roleId = reader, branchIds = new[] { lab.A } });
        foreach (var scope in new[] { "None", "global", "1", "" }) await Deny("scope_invalid", Grant(reader, scope));
        await Deny("duplicate_item", Grant(reader, "Global"), Grant(reader.ToUpperInvariant(), "Branch", lab.A));
        await Deny("duplicate_item", Grant(reader, "Branch", lab.A, lab.A));
        await Deny("branch_not_allowed", Grant(reader, "Global", lab.A));
        await Deny("too_many_items", Enumerable.Range(0, 21).Select(_ => Grant(Guid.NewGuid().ToString(), "Global")).ToArray());
        await lab.Deny("thiếu version", g, "PUT", path, new { grants = Array.Empty<object>() }, 400, "invalid_request");
        await lab.Deny("thiếu grants", g, "PUT", path, new { version = Guid.Empty }, 400, "invalid_request");
        await lab.Deny("JSON sai", g, "PUT", path, new StringContent("{", Encoding.UTF8, "application/json"), 400, "invalid_request");

        var many = Enumerable.Range(0, 301).Select(i => new Branch { Code = $"X{i}", Name = $"X{i}" }).ToArray();
        await lab.App.WithDatabase(async db => { db.Branches.AddRange(many); await db.SaveChangesAsync(); });
        var ids = many.Select(x => x.Id).ToArray();
        await Deny("too_many_items", Grant(reader, "Branch", ids));
        var body = await lab.Grants(user, Grant(reader, "Branch", ids[..300]));
        Assert.True(JsonSerializer.SerializeToUtf8Bytes(body).Length < 14336);
        await Ok(g, "PUT", path, body, 204); // Dòng thiếu phạm vi được khôi phục đúng tập mới.
        Assert.Equal(300, (await Ok(target, "GET", "branches")).Body.GetProperty("totalCount").GetInt32());
        // Dòng Branch rỗng đang lưu được giữ nguyên khi sửa phần khác.
        string old = await lab.RoleId("BranchReaderA");
        await Ok(g, "PUT", $"users/{empty}/roles", await lab.Grants(empty, Grant(old, "Branch"), Grant(reader, "Branch", lab.B)), 204);
        // Chuyển khỏi Branch thì xóa chi nhánh của lần cấp đó.
        await Ok(g, "PUT", path, await lab.Grants(user, Grant(reader, "Assigned")), 204);
        Assert.Equal(0, await lab.Read(db => db.Assignments.CountAsync(x => x.UserId == user)));
    }

    [Fact]
    public async Task Tc03dMissingAndOutOfScopeTargetsAreIdentical()
    {
        await using var lab = await Start(trial);
        string editor = await lab.Role("Editor", [Edit]), other = await lab.User("ub", lab.B), none = await lab.User("un", null);
        await lab.User("e", lab.A, (editor, Scope.Branch, [lab.A]));
        using var ba = await lab.App.SignIn("admin.a");
        using var e = await lab.App.SignIn("e");
        static string Clean(Reply reply) => reply.Raw.Replace(reply.Body.GetProperty("traceId").GetString()!, "");
        async Task Same(HttpClient client, string method, string path, object? body, params string[] ids)
        {
            var replies = new List<string>();
            foreach (var id in ids.Append(Guid.NewGuid().ToString()).Append("khong-phai-guid"))
                replies.Add(Clean(await Fail(client, method, string.Format(path, Uri.EscapeDataString(id)), body, 404, "not_found")));
            Assert.Single(replies.Distinct());
        }
        await Same(ba, "GET", "users/{0}", null, other, none);
        await Same(ba, "GET", "users/{0}/roles", null, other, none);
        await Same(ba, "PUT", "users/{0}/roles", new { version = Guid.Empty, grants = Array.Empty<object>() }, other, none);
        await Same(e, "GET", "branches/{0}/edit-version", null, lab.B.ToString());
        await Same(e, "POST", "branches/{0}/rename", new { name = "x", version = Guid.Empty }, lab.B.ToString());
        await Same(ba, "GET", "branches/{0}", null, lab.B.ToString());
        using var g = await lab.App.SignIn("admin");
        await Same(g, "GET", "roles/{0}", null);
        await Same(g, "GET", "roles/{0}/permissions", null);
        await Same(g, "PUT", "roles/{0}", new { displayName = "x", version = Guid.Empty });
        await Same(g, "PUT", "roles/{0}/permissions", new { permissionKeys = Array.Empty<string>(), version = Guid.Empty });
        // ID không phải GUID không được ghi vào nhật ký.
        Assert.DoesNotContain("khong-phai-guid", JsonSerializer.Serialize(await lab.Audits(0)));
    }

    [Fact]
    public async Task WritesShareOneRateLimitPerAccount()
    {
        await using var lab = await Start(trial);
        using var admin = await lab.App.SignIn("admin");
        using var second = await lab.App.SignIn("admin");
        using var other = await lab.App.SignIn("admin.a");
        for (int i = 0; i < 30; i++)
            await Fail(i % 2 == 0 ? admin : second, "POST", "roles", new { }, 400, "role_code_invalid");
        string id = Guid.NewGuid().ToString();
        foreach (var (method, path) in new[] { ("POST", "roles"), ("POST", "users"), ("PUT", $"users/{id}/roles"), ("PUT", $"roles/{id}"),
            ("PUT", $"roles/{id}/permissions"), ("POST", $"branches/{id}/rename") })
            await lab.Deny($"429 {method} {path}", second, method, path, new { }, 429, "too_many_attempts");
        await Ok(admin, "GET", "roles");
        await lab.Deny("tài khoản khác", other, "POST", "users", NewUser("x1", lab.B), 403, "branch_out_of_scope");
    }
}
