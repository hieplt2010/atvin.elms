using Elms.Domain;

namespace Elms.Application;

public record BranchQuery(int Page, int PageSize, string Sort, string? Search, string? Code)
{
    public bool Valid => Page > 0 && PageSize is >= 1 and <= 100
        && (Page - 1L) * PageSize <= int.MaxValue
        && Sort is "code" or "-code" or "name" or "-name"
        && Search?.Length is not > 256 && Code?.Length is not > 100;
}

public record BranchItem(Guid Id, string Code, string Name);
public record BranchPage(BranchItem[] Items, int Page, int PageSize, int TotalCount, int TotalPages);
public record Profile(string Id, string UserName, string[] Roles, string[] Permissions, string Scope, Guid[] BranchIds,
    AccessItem[] Access);
public record AccessItem(string Permission, string Scope, Guid[] BranchIds);

public interface IBranchReader
{
    Task<Grant[]> ReadRoles(string userId, CancellationToken ct);
    Task<BranchGrant[]> ReadAssignments(string userId, CancellationToken ct);
    Task<Profile> Me(string userId, Grant[] grants, Access access, AccessItem[] items, CancellationToken ct);
    Task<BranchPage> List(Access access, BranchQuery query, CancellationToken ct);
    Task<BranchItem?> Detail(Access access, Guid id, CancellationToken ct);
}

public sealed class Branches(IBranchReader reader, IAdministration administration)
{
    private async Task<Access> ScopeFor(string userId, Grant[] roles, CancellationToken ct) =>
        Access.Resolve(roles, await reader.ReadAssignments(userId, ct));

    // Đã nhận yêu cầu thì phải có quyết định quyền, để từ chối luôn có nhật ký dù trình duyệt đã ngắt kết nối.
    private async Task<Access> Decide(string userId) =>
        await ScopeFor(userId, await reader.ReadRoles(userId, CancellationToken.None), CancellationToken.None);

    public async Task<Profile> Me(string userId, CancellationToken ct)
    {
        var roles = await reader.ReadRoles(userId, ct);
        var authority = await administration.Load(userId, ct);
        var items = Permissions.All.Where(p => authority.Allowed(p.Key)).Select(p => (p.Key, Reach: authority.Execute(p.Key)))
            .Select(x => new AccessItem(x.Key, (x.Reach.Everywhere ? Scope.Global : Scope.Branch).ToString(),
                x.Reach.Branches.Order().ToArray())).ToArray();
        return await reader.Me(userId, roles, await ScopeFor(userId, roles, ct), items, ct);
    }

    public async Task<BranchPage?> List(string userId, BranchQuery query, CancellationToken ct)
    {
        var scope = await Decide(userId);
        return scope.CanRead ? await reader.List(scope, query, ct) : null;
    }

    public async Task<(bool Allowed, BranchItem? Item)> Detail(string userId, Guid id)
    {
        var scope = await Decide(userId);
        // Kết quả rỗng là từ chối ngoài phạm vi, nên truy vấn này cũng không hủy theo kết nối.
        return scope.CanRead ? (true, await reader.Detail(scope, id, CancellationToken.None)) : (false, null);
    }
}
