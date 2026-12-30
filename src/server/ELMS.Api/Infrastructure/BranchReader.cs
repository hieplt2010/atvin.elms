using Elms.Application;
using Elms.Domain;
using Microsoft.EntityFrameworkCore;

namespace Elms.Infrastructure;

public sealed class BranchReader(ElmsDb db) : IBranchReader
{
    public async Task<Grant[]> ReadRoles(string userId, CancellationToken ct) =>
        await (from membership in db.UserRoles
               join role in db.Roles on membership.RoleId equals role.Id
               join granted in db.MembershipScopes on new { membership.UserId, membership.RoleId }
                   equals new { granted.UserId, granted.RoleId } into scopes
               from scope in scopes.DefaultIfEmpty()
               where membership.UserId == userId
               select new Grant(role.Id, role.Name!, scope == null ? Scope.None : scope.Scope, db.RoleClaims.Any(c =>
                   c.RoleId == role.Id && c.ClaimType == "permission" && c.ClaimValue == Access.Permission)))
            .ToArrayAsync(ct);

    public async Task<BranchGrant[]> ReadAssignments(string userId, CancellationToken ct) =>
        await db.Assignments.Where(a => a.UserId == userId)
            .Select(a => new BranchGrant(a.RoleId, a.BranchId)).ToArrayAsync(ct);

    private IQueryable<Branch> Allowed(Access access) => access.Scope switch
    {
        Scope.Global => db.Branches,
        Scope.Branch => db.Branches.Where(b => access.BranchIds.Contains(b.Id)),
        _ => db.Branches.Where(b => false)
    };

    public async Task<Profile> Me(string userId, Grant[] grants, Access access, AccessItem[] items, CancellationToken ct)
    {
        var userName = await db.Users.Where(u => u.Id == userId).Select(u => u.UserName!).SingleAsync(ct);
        return new(userId, userName, grants.Select(g => g.RoleName).ToArray(),
            access.CanRead ? [Access.Permission] : [], access.Scope.ToString(),
            await Allowed(access).OrderBy(b => b.Code).Select(b => b.Id).ToArrayAsync(ct), items);
    }

    public async Task<BranchPage> List(Access access, BranchQuery query, CancellationToken ct)
    {
        var rows = Allowed(access);
        if (!string.IsNullOrWhiteSpace(query.Code))
        {
            string code = query.Code.Trim().ToUpperInvariant();
            rows = rows.Where(b => b.Code == code);
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string term = query.Search.Trim();
            rows = rows.Where(b => b.Code.ToLower().Contains(term.ToLowerInvariant())
                || b.Name.ToLower().Contains(term.ToLowerInvariant()));
        }
        int total = await rows.CountAsync(ct);
        var sorted = query.Sort switch
        {
            "-code" => rows.OrderByDescending(b => b.Code),
            "name" => rows.OrderBy(b => b.Name),
            "-name" => rows.OrderByDescending(b => b.Name),
            _ => rows.OrderBy(b => b.Code)
        };
        var data = await sorted.ThenBy(b => b.Id).Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize).Select(b => new BranchItem(b.Id, b.Code, b.Name)).ToArrayAsync(ct);
        return new(data, query.Page, query.PageSize, total, (int)Math.Ceiling((double)total / query.PageSize));
    }

    public async Task<BranchItem?> Detail(Access access, Guid id, CancellationToken ct) =>
        await Allowed(access).Where(b => b.Id == id)
            .Select(b => new BranchItem(b.Id, b.Code, b.Name)).SingleOrDefaultAsync(ct);
}
