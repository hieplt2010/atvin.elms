namespace Elms.Domain;

public sealed record Permission(string Key, string Module, string ModuleName, string Action, string Name, Scope ScopeKind);

// Danh mục cố định. Chỉ khai báo khóa đã có API thực thi.
public static class Permissions
{
    public const string BranchRead = Access.Permission, BranchUpdate = "branch.update", UserRead = "user.read",
        UserCreate = "user.create", GrantRead = "grant.read", GrantUpdate = "grant.update", RoleRead = "role.read",
        RoleCreate = "role.create", RoleUpdate = "role.update", MatrixRead = "permission.read", MatrixUpdate = "permission.update";

    public static readonly Permission[] All =
    [
        new(BranchRead, "branch", "Chi nhánh", "read", "Xem chi nhánh", Scope.Branch),
        new(BranchUpdate, "branch", "Chi nhánh", "update", "Sửa tên chi nhánh", Scope.Branch),
        new(UserRead, "user", "Người dùng", "read", "Xem người dùng", Scope.Branch),
        new(UserCreate, "user", "Người dùng", "create", "Tạo người dùng", Scope.Branch),
        new(GrantRead, "grant", "Cấp vai trò", "read", "Xem vai trò của người dùng", Scope.Branch),
        new(GrantUpdate, "grant", "Cấp vai trò", "update", "Cấp và thu hồi vai trò", Scope.Branch),
        new(RoleRead, "role", "Vai trò", "read", "Xem vai trò", Scope.Global),
        new(RoleCreate, "role", "Vai trò", "create", "Tạo vai trò", Scope.Global),
        new(RoleUpdate, "role", "Vai trò", "update", "Sửa tên vai trò", Scope.Global),
        new(MatrixRead, "permission", "Ma trận quyền", "read", "Xem ma trận quyền", Scope.Global),
        new(MatrixUpdate, "permission", "Ma trận quyền", "update", "Sửa ma trận quyền", Scope.Global)
    ];

    public static bool Known(string? key) => All.Any(p => p.Key == key);
    public static bool GlobalOnly(string key) => All.Any(p => p.Key == key && p.ScopeKind == Scope.Global);

    // Khóa lạ còn trong dữ liệu xếp cuối để kết quả luôn ổn định.
    public static string[] Sort(IEnumerable<string> keys) => keys.Distinct()
        .OrderBy(k => Known(k) ? Array.FindIndex(All, p => p.Key == k) : int.MaxValue)
        .ThenBy(k => k, StringComparer.Ordinal).ToArray();
}

public sealed record RoleRights(string Id, string Code, string DisplayName, string[] Keys, string[] Delegable)
{
    public IEnumerable<string> Reach => Keys.Union(Delegable);
}

public sealed record Membership(RoleRights Role, Scope Scope, Guid[] BranchIds)
{
    public bool Same(Scope scope, IEnumerable<Guid> branches) =>
        Scope == scope && (scope != Scope.Branch || BranchIds.ToHashSet().SetEquals(branches));
}

public sealed record Coverage(bool Everywhere, HashSet<Guid> Branches)
{
    public bool Includes(Guid? branch) => Everywhere || branch is { } id && Branches.Contains(id);

    // Mọi phạm vi khác Branch và tập chi nhánh rỗng đều đòi độ phủ toàn cục.
    public bool Covers(Scope scope, Guid[] branches) => Everywhere
        || scope == Scope.Branch && branches.Length > 0 && branches.All(Branches.Contains);
}

// Quy tắc chống tự nâng quyền theo tài liệu 24 mục 3A.2.
public sealed class Authority(Membership[] grants)
{
    public Coverage Execute(string key) => Union(grants.Where(g => g.Role.Keys.Contains(key)), Permissions.GlobalOnly(key));
    public Coverage Delegate(string key) => Union(grants.Where(g => g.Role.Delegable.Contains(key)), false);

    public bool Allowed(string key) => grants.Any(g => g.Role.Keys.Contains(key)
        && (g.Scope == Scope.Global || g.Scope == Scope.Branch && !Permissions.GlobalOnly(key)));

    // Một lần cấp nằm trong thẩm quyền khi có cả quyền cấp và quyền ủy nhiệm mọi khóa của vai trò trên phạm vi đó.
    public bool Controls(RoleRights role, Scope scope, Guid[] branches) =>
        Execute(Permissions.GrantUpdate).Covers(scope, branches)
        && role.Reach.All(key => Delegate(key).Covers(scope, branches));

    // Sai khi người nhận có lần cấp ngoài thẩm quyền hoặc không nhìn thấy trọn vẹn, tức là có năng lực cao hơn.
    public bool Manages(Membership[] target) => target.All(g => Controls(g.Role, g.Scope, g.BranchIds)
        && Execute(Permissions.GrantRead).Covers(g.Scope, g.BranchIds));

    // Phần phạm vi có thể cấp vai trò này. Rỗng nghĩa là không cấp được.
    public Coverage Assignable(RoleRights role)
    {
        var limited = role.Reach.Select(Delegate).Append(Execute(Permissions.GrantUpdate)).Where(c => !c.Everywhere).ToArray();
        return limited.Length == 0 ? new(true, [])
            : new(false, limited[0].Branches.Where(id => limited.All(c => c.Branches.Contains(id))).ToHashSet());
    }

    public string? MatrixBlock(RoleRights role, IEnumerable<string> next)
    {
        if (!Allowed(Permissions.MatrixUpdate)) return "forbidden";
        if (grants.Any(g => g.Role.Id == role.Id)) return "self_role";
        return role.Reach.Union(next).All(key => Delegate(key).Everywhere) ? null : "role_exceeds_authority";
    }

    // Quản trị gốc có cả quyền thực thi và ủy nhiệm toàn cục với hai khóa cấp quyền.
    public bool IsRoot => new[] { Permissions.GrantUpdate, Permissions.MatrixUpdate }
        .All(key => Execute(key).Everywhere && Delegate(key).Everywhere);

    private static Coverage Union(IEnumerable<Membership> source, bool globalOnly)
    {
        var rows = source.ToArray();
        if (rows.Any(g => g.Scope == Scope.Global)) return new(true, []);
        return new(false, globalOnly ? [] : rows.Where(g => g.Scope == Scope.Branch).SelectMany(g => g.BranchIds).ToHashSet());
    }
}
