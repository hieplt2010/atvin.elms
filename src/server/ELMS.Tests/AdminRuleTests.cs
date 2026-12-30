using Elms.Domain;
using static Elms.Tests.AdminLab;

namespace Elms.Tests;

// BUG-010. Mỗi ca giữ một điều kiện của tài liệu 24 mục 3A.2: bỏ điều kiện đó thì ca tương ứng phải đỏ.
public sealed class AdminRuleTests : IDisposable
{
    private const string Read = "branch.read", Edit = "branch.update", Matrix = "permission.update";
    private static readonly string[] All = Permissions.All.Select(p => p.Key).ToArray();
    private readonly Trial trial = new();
    public void Dispose() => trial.Dispose();

    private static async Task<object> Keys(AdminLab lab, string role, params string[] keys) =>
        new { permissionKeys = keys, version = await lab.RoleVersion(role) };
    private static string? Blocked(Reply reply)
    {
        string? reason = reply.Body.GetProperty("editBlockedBy").GetString();
        Assert.Equal(reason is null, reply.Body.GetProperty("editable").GetBoolean());
        return reason;
    }

    [Fact]
    public async Task G5RevokingNeedsDelegationOfEveryKey()
    {
        await using var lab = await Start(trial);
        // demo.admin.a có grant.update tại A nhưng không được ủy nhiệm các khóa của chính vai trò quản trị chi nhánh.
        string user = await lab.User("t", lab.A, (await lab.RoleId("DemoBranchAdmin"), Scope.Branch, [lab.A]));
        using var ba = await lab.App.SignIn("admin.a");
        await lab.Deny("gỡ quyền không được ủy nhiệm", ba, "PUT", $"users/{user}/roles", await lab.Grants(user), 403, "target_exceeds_authority");
        Assert.Equal("target_exceeds_authority", Blocked(await Ok(ba, "GET", $"users/{user}/roles")));
    }

    [Fact]
    public async Task G5RevokingNeedsFullViewThroughGrantRead()
    {
        await using var lab = await Start(trial);
        string user = await lab.User("t", lab.A, (await lab.Role("Reader", [Read]), Scope.Branch, [lab.A, lab.B]));
        // Đủ quyền cấp và ủy nhiệm ở cả hai chi nhánh, chỉ đọc được lần cấp tại A.
        await lab.User("w", null, (await lab.Role("Granter", ["grant.update"], [Read]), Scope.Branch, [lab.A, lab.B]),
            (await lab.Role("Viewer", ["grant.read"]), Scope.Branch, [lab.A]));
        using var w = await lab.App.SignIn("w");
        await lab.Deny("gỡ quyền không thấy trọn vẹn", w, "PUT", $"users/{user}/roles", await lab.Grants(user), 403, "target_exceeds_authority");
    }

    [Fact]
    public async Task G5AuthorityIsDecidedBeforeG6Version()
    {
        await using var lab = await Start(trial);
        string user = await lab.User("t", lab.A, (await lab.Role("Editor", [Edit]), Scope.Branch, [lab.B]));
        using var ba = await lab.App.SignIn("admin.a");
        await lab.Deny("version sai", ba, "PUT", $"users/{user}/roles", new { version = Guid.NewGuid(), grants = Array.Empty<object>() },
            403, "target_exceeds_authority");
    }

    [Fact]
    public async Task P4SelfRoleAppliesToBranchScope()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("Reader", [Read]);
        await lab.User("x", null, (await lab.Role("Editor", [Matrix], All), Scope.Global, []), (role, Scope.Branch, [lab.A]));
        using var x = await lab.App.SignIn("x");
        await lab.Deny("vai trò giữ ở chi nhánh", x, "PUT", $"roles/{role}/permissions", await Keys(lab, role, Read, Edit), 403, "self_role");
    }

    [Fact]
    public async Task P5CoversDelegableKeysOfTargetRole()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("Target", [], [Edit]);
        await lab.User("m", null, (await lab.Role("Editor", [Matrix], [Read]), Scope.Global, []));
        using var m = await lab.App.SignIn("m");
        await lab.Deny("khóa ủy nhiệm của vai trò đích", m, "PUT", $"roles/{role}/permissions", await Keys(lab, role, Read), 403, "role_exceeds_authority");
    }

    [Fact]
    public async Task P5NeedsGlobalDelegation()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("Target");
        await lab.User("m", null, (await lab.Role("Editor", [Matrix]), Scope.Global, []), (await lab.Role("Delegate", [], [Read]), Scope.Branch, [lab.A]));
        using var m = await lab.App.SignIn("m");
        await lab.Deny("ủy nhiệm theo chi nhánh", m, "PUT", $"roles/{role}/permissions", await Keys(lab, role, Read), 403, "role_exceeds_authority");
    }

    [Fact]
    public async Task P5AuthorityIsDecidedBeforeP6Version()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("Target", [Edit]);
        await lab.User("m", null, (await lab.Role("Editor", [Matrix], [Read]), Scope.Global, []));
        using var m = await lab.App.SignIn("m");
        await lab.Deny("version sai", m, "PUT", $"roles/{role}/permissions", new { permissionKeys = new[] { Read }, version = Guid.NewGuid() },
            403, "role_exceeds_authority");
    }

    [Fact]
    public async Task RootNeedsDelegationNotOnlyExecution()
    {
        await using var lab = await Start(trial);
        string root = await lab.UserId("demo.admin");
        // Có đủ hai khóa toàn cục nhưng không được ủy nhiệm nên không thay được quản trị gốc.
        await lab.User("z", null, (await lab.Role("NotRoot", ["grant.update", Matrix]), Scope.Global, []));
        await lab.User("p", null, (await lab.Role("Granter", ["grant.read", "grant.update"], All), Scope.Global, []));
        using var p = await lab.App.SignIn("p");
        await lab.Deny("gỡ gốc duy nhất", p, "PUT", $"users/{root}/roles", await lab.Grants(root), 409, "last_global_admin");
    }

    [Fact]
    public async Task DelegationIgnoresGlobalOnlyScopeKind()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("RoleReader", ["role.read"]), user = await lab.User("t", lab.A);
        await lab.User("d", null, (await lab.Role("Granter", ["grant.read", "grant.update"], ["role.read"]), Scope.Branch, [lab.A]));
        using var d = await lab.App.SignIn("d");
        await Ok(d, "PUT", $"users/{user}/roles", await lab.Grants(user, Grant(role, "Branch", lab.A)), 204);
        // Cấp được nhưng khóa chỉ có tác dụng ở phạm vi Global.
        using var target = await lab.App.SignIn("t");
        await lab.Deny("khóa Global ở chi nhánh", target, "GET", "roles", null, 403, "forbidden");
    }

    [Fact]
    public async Task HiddenGrantsCoversBranchesInsideOneGrant()
    {
        await using var lab = await Start(trial);
        string user = await lab.User("t", lab.A, (await lab.Role("Reader", [Read]), Scope.Branch, [lab.A, lab.B]));
        using var ba = await lab.App.SignIn("admin.a");
        var view = await Ok(ba, "GET", $"users/{user}/roles");
        var grant = Assert.Single(view.Body.GetProperty("grants").EnumerateArray());
        Assert.Equal(lab.A, Assert.Single(grant.GetProperty("branchIds").EnumerateArray()).GetGuid());
        Assert.DoesNotContain(lab.B.ToString(), view.Raw);
        Assert.True(view.Body.GetProperty("hiddenGrants").GetBoolean());
    }

    [Fact]
    public async Task GrantViewerWithoutUpdateIsBlockedAsForbidden()
    {
        await using var lab = await Start(trial);
        string user = await lab.User("t", lab.A), viewer = await lab.Role("Viewer", ["grant.read"]);
        await lab.User("v", null, (viewer, Scope.Branch, [lab.A]));
        await lab.User("w", null, (viewer, Scope.Branch, [lab.A]), (await lab.Role("Granter", ["grant.update"]), Scope.Branch, [lab.B]));
        foreach (var name in new[] { "v", "w" }) // w chỉ có grant.update ở chi nhánh khác.
        {
            using var client = await lab.App.SignIn(name);
            var view = await Ok(client, "GET", $"users/{user}/roles");
            Assert.Equal((name, "forbidden"), (name, Blocked(view)));
            Assert.Empty(view.Body.GetProperty("assignableRoles").EnumerateArray());
        }
    }

    [Fact]
    public async Task MatrixViewerWithoutUpdateIsBlockedAsForbidden()
    {
        await using var lab = await Start(trial);
        string role = await lab.Role("Target", [Read]);
        await lab.User("v", null, (await lab.Role("Viewer", ["permission.read"], All), Scope.Global, []));
        using var v = await lab.App.SignIn("v");
        Assert.Equal("forbidden", Blocked(await Ok(v, "GET", $"roles/{role}/permissions")));
    }
}
