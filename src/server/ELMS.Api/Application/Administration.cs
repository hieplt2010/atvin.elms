using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Elms.Domain;

namespace Elms.Application;

public record ListPage<T>(T[] Items, int Page, int PageSize, int TotalCount, int TotalPages);
public record UserItem(string Id, string UserName, bool Working, Guid? ManagementBranchId);
public record RoleItem(string Id, string Code, string DisplayName, Guid Version);
public record PermissionItem(string Key, string Module, string ModuleName, string Action, string Name, string ScopeKind);
public record PermissionCatalog(PermissionItem[] Items);
public record RoleMatrix(string RoleId, string[] PermissionKeys, Guid Version, string[] DelegableKeys, bool Editable, string? EditBlockedBy);
public record GrantItem(string RoleId, string RoleCode, string RoleDisplayName, string Scope, Guid[] BranchIds, string[] PermissionKeys);
public record AssignableRole(string RoleId, string Code, string DisplayName, string[] PermissionKeys, string[] Scopes, Guid[]? BranchIds);
public record UserGrants(string UserId, Guid Version, GrantItem[] Grants, bool HiddenGrants, bool Editable, string? EditBlockedBy,
    AssignableRole[] AssignableRoles);
public record EditVersion(Guid Version);

public record NewUser(string? UserName, [property: JsonRequired] Guid? ManagementBranchId, string? InitialPassword, string? ConfirmPassword);
public record NewRole(string? Code, string? DisplayName);
public record RoleRename(string? DisplayName, Guid? Version);
public record MatrixInput(string?[]? PermissionKeys, Guid? Version);
public record GrantInput(Guid? RoleId, string? Scope, Guid[]? BranchIds);
public record GrantsInput(Guid? Version, GrantInput?[]? Grants);
public record BranchRename(string? Name, Guid? Version);

// Code khác null nghĩa là bị từ chối. Body chỉ có khi thành công.
public sealed record Outcome(int Status, string? Code = null, object? Body = null, string? Location = null);
public sealed record Caller(string UserId, string SessionId, string TraceId);

// Filters là mọi tham số đã nhận. Tham số lạ, lặp hoặc sai kiểu làm Parse trả null.
public sealed record ListInput(int Page, int PageSize, string Sort, string? Search, IReadOnlyDictionary<string, string> Filters)
{
    public static ListInput? Parse(IEnumerable<KeyValuePair<string, string[]>> query, string[] sorts, params string[] extra)
    {
        var values = new Dictionary<string, string>();
        string[] known = ["page", "pageSize", "sort", "search", .. extra];
        foreach (var (name, items) in query)
            if (items.Length != 1 || !known.Contains(name) || !values.TryAdd(name, items[0])) return null;
        int Number(string name, int fallback) => !values.TryGetValue(name, out var text) ? fallback
            : int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) ? value : 0;
        int page = Number("page", 1), size = Number("pageSize", 20);
        string sort = values.GetValueOrDefault("sort", sorts[0]);
        string? search = values.GetValueOrDefault("search");
        if (page < 1 || size is < 1 or > 100 || (page - 1L) * size > int.MaxValue
            || !sorts.Contains(sort) || search?.Length > 256) return null;
        return new(page, size, sort, string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLowerInvariant(), values);
    }
}

public interface IAdministration
{
    Task<Authority> Load(string userId, CancellationToken ct);
    Task<Outcome> Users(ListInput input, Coverage visible, Guid? branchId, bool? working, CancellationToken ct);
    Task<Outcome> User(Authority me, string id);
    Task<Outcome> CreateUser(Caller caller, NewUser input);
    Task<Outcome> Grants(Authority me, string actor, string id);
    Task<Outcome> SaveGrants(Caller caller, string id, GrantsInput input);
    Task<Outcome> Roles(ListInput input, string? code, CancellationToken ct);
    Task<Outcome> Role(string id);
    Task<Outcome> CreateRole(Caller caller, NewRole input);
    Task<Outcome> RenameRole(Caller caller, string id, RoleRename input);
    Task<Outcome> Matrix(Authority me, string id);
    Task<Outcome> SaveMatrix(Caller caller, string id, MatrixInput input);
    Task<Outcome> BranchVersion(Authority me, Guid id);
    Task<Outcome> RenameBranch(Caller caller, Guid id, BranchRename input);
}

// Quyết định quyền hành động và hình thức. Đọc quyền không hủy theo kết nối để từ chối luôn có nhật ký.
public sealed class Administration(IAdministration store)
{
    private static readonly Outcome Forbidden = new(403, "forbidden");

    // Quyền được xét trước hình thức, hình thức trước mọi truy vấn tài nguyên đích.
    private async Task<Outcome> When(string actor, string key, Func<string?> check, Func<Authority, Task<Outcome>> run)
    {
        var me = await store.Load(actor, CancellationToken.None);
        if (!me.Allowed(key)) return Forbidden;
        return check() is { } code ? new(400, code) : await run(me);
    }

    private static string? None() => null;

    public Task<Outcome> Users(string actor, IEnumerable<KeyValuePair<string, string[]>> query, CancellationToken ct)
    {
        ListInput? input = null;
        Guid? branch = null;
        bool? working = null;
        return When(actor, Permissions.UserRead, () =>
        {
            input = ListInput.Parse(query, ["userName", "-userName"], "branchId", "working");
            if (input is null) return "invalid_request";
            if (input.Filters.TryGetValue("branchId", out var text))
            {
                if (!Guid.TryParse(text, out var id)) return "invalid_request";
                branch = id;
            }
            if (input.Filters.TryGetValue("working", out var flag))
            {
                if (flag is not ("true" or "false")) return "invalid_request";
                working = flag == "true";
            }
            return null;
        }, me => store.Users(input!, me.Execute(Permissions.UserRead), branch, working, ct));
    }

    public Task<Outcome> User(string actor, string id) => When(actor, Permissions.UserRead, None, me => store.User(me, id));
    public Task<Outcome> CreateUser(Caller caller, NewUser input) =>
        When(caller.UserId, Permissions.UserCreate, () => AdminRules.Check(input), _ => store.CreateUser(caller, input));
    public Task<Outcome> Grants(string actor, string id) =>
        When(actor, Permissions.GrantRead, None, me => store.Grants(me, actor, id));
    public Task<Outcome> SaveGrants(Caller caller, string id, GrantsInput input) =>
        When(caller.UserId, Permissions.GrantUpdate, () => AdminRules.Check(input), _ => store.SaveGrants(caller, id, input));

    public Task<Outcome> Roles(string actor, IEnumerable<KeyValuePair<string, string[]>> query, CancellationToken ct)
    {
        ListInput? input = null;
        return When(actor, Permissions.RoleRead,
            () => (input = ListInput.Parse(query, ["code", "-code", "displayName", "-displayName"], "code")) is null ? "invalid_request" : null,
            _ => store.Roles(input!, input!.Filters.GetValueOrDefault("code"), ct));
    }

    public Task<Outcome> Role(string actor, string id) => When(actor, Permissions.RoleRead, None, _ => store.Role(id));
    public Task<Outcome> CreateRole(Caller caller, NewRole input) =>
        When(caller.UserId, Permissions.RoleCreate, () => AdminRules.Check(input), _ => store.CreateRole(caller, input));
    public Task<Outcome> RenameRole(Caller caller, string id, RoleRename input) =>
        When(caller.UserId, Permissions.RoleUpdate, () => AdminRules.Check(input), _ => store.RenameRole(caller, id, input));

    public async Task<Outcome> Catalog(string actor, bool hasQuery)
    {
        var me = await store.Load(actor, CancellationToken.None);
        if (!me.Allowed(Permissions.MatrixRead) && !me.Allowed(Permissions.GrantRead)) return Forbidden;
        return hasQuery ? new(400, "invalid_request") : new(200, Body: new PermissionCatalog(Permissions.All.Select(p =>
            new PermissionItem(p.Key, p.Module, p.ModuleName, p.Action, p.Name, p.ScopeKind.ToString())).ToArray()));
    }

    public Task<Outcome> Matrix(string actor, string id) => When(actor, Permissions.MatrixRead, None, me => store.Matrix(me, id));
    public Task<Outcome> SaveMatrix(Caller caller, string id, MatrixInput input) =>
        When(caller.UserId, Permissions.MatrixUpdate, () => AdminRules.Check(input), _ => store.SaveMatrix(caller, id, input));
    public Task<Outcome> BranchVersion(string actor, Guid id) =>
        When(actor, Permissions.BranchUpdate, None, me => store.BranchVersion(me, id));
    public Task<Outcome> RenameBranch(Caller caller, Guid id, BranchRename input) =>
        When(caller.UserId, Permissions.BranchUpdate, () => AdminRules.Check(input), _ => store.RenameBranch(caller, id, input));
}

// Kiểm tra hình thức, không phụ thuộc dữ liệu đang lưu. Trả null khi hợp lệ.
public static partial class AdminRules
{
    public static readonly string[] Scopes = [nameof(Scope.Global), nameof(Scope.Branch), nameof(Scope.Assigned), nameof(Scope.Customer)];

    [GeneratedRegex(@"\A[A-Za-z0-9._-]{1,64}\z")]
    private static partial Regex RoleCode();
    [GeneratedRegex(@"\A[A-Za-z0-9._@+-]{1,128}\z")]
    private static partial Regex UserName();

    private static bool Label(string? text) => text?.Trim() is { Length: >= 1 and <= 150 } value && !value.Any(char.IsControl);

    public static string? Check(NewUser input)
    {
        if (input.UserName is null || !UserName().IsMatch(input.UserName.Trim())) return "user_name_invalid";
        if (string.IsNullOrWhiteSpace(input.InitialPassword) || string.IsNullOrWhiteSpace(input.ConfirmPassword))
            return "password_required";
        if (input.InitialPassword.Length > 1024 || input.ConfirmPassword.Length > 1024) return "password_too_long";
        return input.InitialPassword == input.ConfirmPassword ? null : "password_mismatch";
    }

    public static string? Check(NewRole input) =>
        input.Code is null || !RoleCode().IsMatch(input.Code.Trim()) ? "role_code_invalid"
        : Label(input.DisplayName) ? null : "display_name_invalid";

    public static string? Check(RoleRename input) =>
        input.Version is null ? "invalid_request" : Label(input.DisplayName) ? null : "display_name_invalid";

    public static string? Check(BranchRename input) =>
        input.Version is null ? "invalid_request" : Label(input.Name) ? null : "name_invalid";

    public static string? Check(MatrixInput input)
    {
        if (input.Version is null || input.PermissionKeys is not { } keys || keys.Contains(null)) return "invalid_request";
        if (!keys.All(Permissions.Known)) return "permission_unknown";
        return keys.Distinct().Count() == keys.Length ? null : "duplicate_item";
    }

    public static string? Check(GrantsInput input)
    {
        if (input.Version is null || input.Grants is not { } grants || grants.Any(g => g?.RoleId is null)) return "invalid_request";
        if (grants.Any(g => g!.Scope is null)) return "scope_required";
        if (grants.Any(g => !Scopes.Contains(g!.Scope))) return "scope_invalid";
        if (grants.DistinctBy(g => g!.RoleId).Count() != grants.Length
            || grants.Any(g => g!.BranchIds is { } ids && ids.Distinct().Count() != ids.Length)) return "duplicate_item";
        if (grants.Any(g => g!.Scope != nameof(Scope.Branch) && g.BranchIds is { Length: > 0 })) return "branch_not_allowed";
        return grants.Length > 20 || grants.Sum(g => g!.BranchIds?.Length ?? 0) > 300 ? "too_many_items" : null;
    }
}
