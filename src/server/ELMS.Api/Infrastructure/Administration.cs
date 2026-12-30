using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Elms.Application;
using Elms.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Elms.Infrastructure;

public sealed class AdministrationStore(ElmsDb db, UserManager<Account> users, RoleManager<Role> roles, ISessions sessions,
    IAudit audit) : IAdministration
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };
    private static readonly Outcome NotFound = new(404, "not_found");
    private static readonly Outcome Stale = new(409, "version_conflict");
    private static readonly Outcome Saved = new(204);

    private IQueryable<IdentityRoleClaim<string>> Claims => db.RoleClaims.Where(c => c.ClaimType == "permission" && c.ClaimValue != null);

    private async Task<RoleRights[]> Rights(IQueryable<Role> source, CancellationToken ct)
    {
        var rows = await source.OrderBy(r => r.NormalizedName).Select(r => new { r.Id, r.Name, r.DisplayName }).ToArrayAsync(ct);
        var ids = rows.Select(r => r.Id).ToArray();
        var keys = (await Claims.Where(c => ids.Contains(c.RoleId)).Select(c => new { c.RoleId, c.ClaimValue }).ToArrayAsync(ct))
            .ToLookup(c => c.RoleId, c => c.ClaimValue!);
        var delegable = (await db.DelegablePermissions.AsNoTracking().Where(d => ids.Contains(d.RoleId)).ToArrayAsync(ct))
            .ToLookup(d => d.RoleId, d => d.PermissionKey);
        return rows.Select(r => new RoleRights(r.Id, r.Name!, r.DisplayName, Permissions.Sort(keys[r.Id]),
            Permissions.Sort(delegable[r.Id]))).ToArray();
    }

    private async Task<Membership[]> Memberships(string userId, CancellationToken ct)
    {
        // Thiếu dòng phạm vi cho Scope.None, không cấp quyền nào.
        var scopes = await (from m in db.UserRoles
                            join s in db.MembershipScopes on new { m.UserId, m.RoleId } equals new { s.UserId, s.RoleId } into found
                            from s in found.DefaultIfEmpty()
                            where m.UserId == userId
                            select new { m.RoleId, Scope = s == null ? Scope.None : s.Scope }).ToDictionaryAsync(x => x.RoleId, x => x.Scope, ct);
        if (scopes.Count == 0) return [];
        var branches = (await db.Assignments.Where(a => a.UserId == userId).Select(a => new { a.RoleId, a.BranchId }).ToArrayAsync(ct))
            .ToLookup(a => a.RoleId, a => a.BranchId);
        var held = await Rights(db.Roles.Where(r => db.UserRoles.Any(m => m.UserId == userId && m.RoleId == r.Id)), ct);
        return held.Select(r => scopes.GetValueOrDefault(r.Id) is var scope && scope == Scope.Branch
            ? new Membership(r, scope, branches[r.Id].Order().ToArray()) : new Membership(r, scope, [])).ToArray();
    }

    public async Task<Authority> Load(string userId, CancellationToken ct) => new(await Memberships(userId, ct));

    // 2: còn quản trị gốc không bị khóa. 1: chỉ còn gốc đang bị khóa tạm. 0: không còn.
    // Lệnh làm giảm mức bị từ chối, nên người ngoài không vô hiệu được chốt bằng cách đăng nhập sai.
    private async Task<int> RootLevel()
    {
        var rows = await (from s in db.MembershipScopes
                          join u in db.Users on s.UserId equals u.Id
                          where s.Scope == Scope.Global && u.Working
                          select new { s.UserId, s.RoleId, u.LockoutEnd }).ToArrayAsync();
        var ids = rows.Select(r => r.RoleId).Distinct().ToArray();
        var rights = (await Rights(db.Roles.Where(r => ids.Contains(r.Id)), CancellationToken.None)).ToDictionary(r => r.Id);
        var now = DateTimeOffset.UtcNow;
        return rows.GroupBy(r => (r.UserId, Locked: r.LockoutEnd > now))
            .Where(g => new Authority(g.Select(r => new Membership(rights[r.RoleId], Scope.Global, [])).ToArray()).IsRoot)
            .Select(g => g.Key.Locked ? 1 : 2).DefaultIfEmpty().Max();
    }

    // Quyết định cuối cùng nằm trong giao dịch ghi. Đọc lại phiên và quyền để loại thay đổi xen giữa.
    private async Task<Outcome> Write(Caller caller, string key, Func<Authority, Task<Outcome>> run)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await sessions.IsActive(caller.UserId, caller.SessionId, CancellationToken.None)) return new(401, "session_invalid");
        var me = await Load(caller.UserId, CancellationToken.None);
        if (!me.Allowed(key)) return new(403, "forbidden");
        db.Actor = caller.UserId;
        var result = await run(me);
        if (result.Code is null) await tx.CommitAsync();
        return result;
    }

    private Task Record(Caller caller, string action, int status, string resource, Guid id, string summary, object changes,
        Guid? branch = null) => audit.Save(action, status, caller.TraceId, caller.UserId, resource, CancellationToken.None, id,
            new AuditDetail(branch, summary, JsonSerializer.Serialize(changes, Json)));

    private static ListPage<T> Page<T>(ListInput input, T[] items, int total) =>
        new(items, input.Page, input.PageSize, total, (int)Math.Ceiling((double)total / input.PageSize));

    public async Task<Outcome> Users(ListInput input, Coverage visible, Guid? branchId, bool? working, CancellationToken ct)
    {
        var rows = db.Users.AsNoTracking();
        if (!visible.Everywhere)
        {
            var allowed = visible.Branches.ToArray();
            rows = rows.Where(u => u.ManagementBranchId != null && allowed.Contains(u.ManagementBranchId.Value));
        }
        if (branchId is { } branch) rows = rows.Where(u => u.ManagementBranchId == branch);
        if (working is { } state) rows = rows.Where(u => u.Working == state);
        if (input.Search is { } term) rows = rows.Where(u => u.UserName!.ToLower().Contains(term));
        int total = await rows.CountAsync(ct);
        var sorted = input.Sort == "userName" ? rows.OrderBy(u => u.NormalizedUserName) : rows.OrderByDescending(u => u.NormalizedUserName);
        var items = await sorted.ThenBy(u => u.Id).Skip((input.Page - 1) * input.PageSize).Take(input.PageSize)
            .Select(u => new UserItem(u.Id, u.UserName!, u.Working, u.ManagementBranchId)).ToArrayAsync(ct);
        return new(200, Body: Page(input, items, total));
    }

    public async Task<Outcome> User(Authority me, string id)
    {
        var item = await db.Users.Where(u => u.Id == id)
            .Select(u => new UserItem(u.Id, u.UserName!, u.Working, u.ManagementBranchId)).SingleOrDefaultAsync();
        return item is not null && me.Execute(Permissions.UserRead).Includes(item.ManagementBranchId) ? new(200, Body: item) : NotFound;
    }

    public async Task<Outcome> CreateUser(Caller caller, NewUser input)
    {
        var account = new Account { UserName = input.UserName!.Trim(), Working = true, ManagementBranchId = input.ManagementBranchId };
        foreach (var validator in users.PasswordValidators)
            if (!(await validator.ValidateAsync(users, account, input.InitialPassword)).Succeeded) return new(400, "password_policy");
        // Băm trước giao dịch để không giữ khóa ghi.
        account.PasswordHash = users.PasswordHasher.HashPassword(account, input.InitialPassword!);
        return await Write(caller, Permissions.UserCreate, async me =>
        {
            if (!me.Execute(Permissions.UserCreate).Includes(input.ManagementBranchId)) return new(403, "branch_out_of_scope");
            if (input.ManagementBranchId is { } branch && !await db.Branches.AnyAsync(b => b.Id == branch)) return new(400, "branch_unknown");
            var result = await users.CreateAsync(account);
            if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateUserName))) return new(409, "user_name_taken");
            if (!result.Succeeded) return new(400, "user_name_invalid");
            await Record(caller, "user.created", 201, "User", Guid.Parse(account.Id), "Tạo người dùng",
                new { account.ManagementBranchId }, account.ManagementBranchId);
            return new(201, Body: new UserItem(account.Id, account.UserName, true, account.ManagementBranchId),
                Location: $"/api/v1/users/{account.Id}");
        });
    }

    private sealed record Target(string Id, Guid? BranchId, Guid Version);
    private Task<Target?> FindTarget(string id) => db.Users.Where(u => u.Id == id)
        .Select(u => new Target(u.Id, u.ManagementBranchId, u.GrantsVersion)).SingleOrDefaultAsync();

    public async Task<Outcome> Grants(Authority me, string actor, string id)
    {
        var target = await FindTarget(id);
        var visible = me.Execute(Permissions.GrantRead);
        if (target is null || !visible.Includes(target.BranchId)) return NotFound;
        var current = await Memberships(id, CancellationToken.None);
        var shown = current.Select(g => visible.Everywhere ? g : g with { BranchIds = g.BranchIds.Where(visible.Branches.Contains).ToArray() })
            .Where(g => visible.Everywhere || g.Scope == Scope.Branch && g.BranchIds.Length > 0).ToArray();
        bool hidden = shown.Length != current.Length || shown.Sum(g => g.BranchIds.Length) != current.Sum(g => g.BranchIds.Length);
        string? blocked = !me.Allowed(Permissions.GrantUpdate) || !me.Execute(Permissions.GrantUpdate).Includes(target.BranchId) ? "forbidden"
            : actor == id ? "self_grant" : me.Manages(current) ? null : "target_exceeds_authority";
        var assignable = blocked is not null ? [] : (await Rights(db.Roles, CancellationToken.None))
            .Select(role => (Role: role, Reach: me.Assignable(role))).Where(x => x.Reach.Everywhere || x.Reach.Branches.Count > 0)
            .Select(x => new AssignableRole(x.Role.Id, x.Role.Code, x.Role.DisplayName, x.Role.Keys,
                x.Reach.Everywhere ? AdminRules.Scopes : [nameof(Scope.Branch)],
                x.Reach.Everywhere ? null : x.Reach.Branches.Order().ToArray())).ToArray();
        return new(200, Body: new UserGrants(id, target.Version, shown.Select(g => new GrantItem(g.Role.Id, g.Role.Code,
            g.Role.DisplayName, g.Scope.ToString(), g.BranchIds, g.Role.Keys)).ToArray(), hidden, blocked is null, blocked, assignable));
    }

    public Task<Outcome> SaveGrants(Caller caller, string id, GrantsInput input) => Write(caller, Permissions.GrantUpdate, async me =>
    {
        var reach = me.Execute(Permissions.GrantUpdate);
        var target = await FindTarget(id);
        if (target is null || !reach.Includes(target.BranchId)) return NotFound;
        if (caller.UserId == id) return new(403, "self_grant");
        var current = (await Memberships(id, CancellationToken.None)).ToDictionary(g => g.Role.Id);
        if (!me.Manages(current.Values.ToArray())) return new(403, "target_exceeds_authority");
        if (target.Version != input.Version) return Stale;

        var wanted = input.Grants!.Select(g => (RoleId: g!.RoleId!.Value.ToString(), Scope: Enum.Parse<Scope>(g.Scope!),
            BranchIds: g.BranchIds ?? [])).ToDictionary(g => g.RoleId);
        if (wanted.Values.Any(g => g.Scope == Scope.Branch && g.BranchIds.Length == 0
            && !(current.TryGetValue(g.RoleId, out var old) && old.Same(g.Scope, g.BranchIds)))) return new(400, "branch_required");

        var ids = wanted.Keys.ToArray();
        var rights = (await Rights(db.Roles.Where(r => ids.Contains(r.Id)), CancellationToken.None)).ToDictionary(r => r.Id);
        if (reach.Everywhere)
        {
            if (rights.Count != ids.Length) return new(400, "role_unknown");
            var branches = wanted.Values.SelectMany(g => g.BranchIds).Distinct().ToArray();
            if (await db.Branches.CountAsync(b => branches.Contains(b.Id)) != branches.Length) return new(400, "branch_unknown");
        }
        if (wanted.Values.Any(g => !rights.TryGetValue(g.RoleId, out var role) || !me.Controls(role, g.Scope, g.BranchIds)))
            return new(403, "grant_exceeds_authority");

        var added = wanted.Values.Where(g => !current.ContainsKey(g.RoleId)).ToArray();
        var removed = current.Values.Where(g => !wanted.ContainsKey(g.Role.Id)).ToArray();
        var changed = wanted.Values.Where(g => current.TryGetValue(g.RoleId, out var old) && !old.Same(g.Scope, g.BranchIds)).ToArray();
        if (added.Length + removed.Length + changed.Length == 0) return Saved;

        int before = await RootLevel();
        var version = Guid.NewGuid();
        var now = DateTime.UtcNow;
        if (await db.Users.Where(u => u.Id == id && u.GrantsVersion == target.Version).ExecuteUpdateAsync(setters => setters
            .SetProperty(u => u.GrantsVersion, version)
            .SetProperty(u => EF.Property<string>(u, "UpdatedBy"), caller.UserId)
            .SetProperty(u => EF.Property<DateTime>(u, "UpdatedAtUtc"), now)) != 1) return Stale;

        // Không gỡ rồi thêm lại vai trò giữ nguyên, vì khóa ngoại ghép sẽ xóa luôn phạm vi và chi nhánh.
        var links = await db.UserRoles.Where(x => x.UserId == id).ToDictionaryAsync(x => x.RoleId);
        var scopes = await db.MembershipScopes.Where(x => x.UserId == id).ToDictionaryAsync(x => x.RoleId);
        var assignments = (await db.Assignments.Where(x => x.UserId == id).ToArrayAsync()).ToLookup(x => x.RoleId);
        foreach (var old in removed)
        {
            db.Assignments.RemoveRange(assignments[old.Role.Id]);
            if (scopes.TryGetValue(old.Role.Id, out var scope)) db.MembershipScopes.Remove(scope);
            db.UserRoles.Remove(links[old.Role.Id]);
        }
        foreach (var g in added.Concat(changed))
        {
            if (!links.ContainsKey(g.RoleId)) db.UserRoles.Add(new IdentityUserRole<string> { UserId = id, RoleId = g.RoleId });
            if (scopes.TryGetValue(g.RoleId, out var scope)) scope.Scope = g.Scope;
            else db.MembershipScopes.Add(new MembershipScope { UserId = id, RoleId = g.RoleId, Scope = g.Scope });
            var rows = assignments[g.RoleId].ToArray();
            db.Assignments.RemoveRange(rows.Where(x => !g.BranchIds.Contains(x.BranchId)));
            db.Assignments.AddRange(g.BranchIds.Except(rows.Select(x => x.BranchId))
                .Select(branch => new Assignment { UserId = id, RoleId = g.RoleId, BranchId = branch }));
        }
        await db.SaveChangesAsync();
        if (await RootLevel() < before) return new(409, "last_global_admin");

        static object Range(Scope scope, Guid[] ids) => new { scope = scope.ToString(), branchIds = ids.Order() };
        var touched = added.Concat(changed).Select(g => (g.Scope, g.BranchIds))
            .Concat(removed.Concat(changed.Select(g => current[g.RoleId])).Select(g => (g.Scope, g.BranchIds)));
        bool local = target.BranchId is { } home && touched.All(x => x.Scope == Scope.Branch && x.BranchIds is [var only] && only == home);
        await Record(caller, "user.grants.updated", 204, "User", Guid.Parse(id), "Thay đổi vai trò của người dùng", new
        {
            added = added.Select(g => new { g.RoleId, permissionKeys = rights[g.RoleId].Keys, scope = g.Scope.ToString(), branchIds = g.BranchIds.Order() }),
            removed = removed.Select(g => new { roleId = g.Role.Id, permissionKeys = g.Role.Keys, scope = g.Scope.ToString(), g.BranchIds }),
            changed = changed.Select(g => new
            {
                g.RoleId, permissionKeys = rights[g.RoleId].Keys,
                before = Range(current[g.RoleId].Scope, current[g.RoleId].BranchIds), after = Range(g.Scope, g.BranchIds)
            })
        }, local ? target.BranchId : null);
        return Saved;
    });

    private static IQueryable<RoleItem> Items(IQueryable<Role> source) =>
        source.Select(r => new RoleItem(r.Id, r.Name!, r.DisplayName, EF.Property<Guid>(r, "Version")));

    public async Task<Outcome> Roles(ListInput input, string? code, CancellationToken ct)
    {
        var rows = db.Roles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(code))
        {
            string exact = roles.NormalizeKey(code.Trim())!;
            rows = rows.Where(r => r.NormalizedName == exact);
        }
        if (input.Search is { } term) rows = rows.Where(r => r.Name!.ToLower().Contains(term) || r.DisplayName.ToLower().Contains(term));
        int total = await rows.CountAsync(ct);
        var sorted = input.Sort switch
        {
            "-code" => rows.OrderByDescending(r => r.NormalizedName),
            "displayName" => rows.OrderBy(r => r.DisplayName.ToLower()),
            "-displayName" => rows.OrderByDescending(r => r.DisplayName.ToLower()),
            _ => rows.OrderBy(r => r.NormalizedName)
        };
        var items = await Items(sorted.ThenBy(r => r.Id).Skip((input.Page - 1) * input.PageSize).Take(input.PageSize)).ToArrayAsync(ct);
        return new(200, Body: Page(input, items, total));
    }

    public async Task<Outcome> Role(string id) =>
        await Items(db.Roles.Where(r => r.Id == id)).SingleOrDefaultAsync() is { } item ? new(200, Body: item) : NotFound;

    public Task<Outcome> CreateRole(Caller caller, NewRole input) => Write(caller, Permissions.RoleCreate, async _ =>
    {
        var role = new Role { Name = input.Code!.Trim(), DisplayName = input.DisplayName!.Trim() };
        var result = await roles.CreateAsync(role);
        if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateRoleName))) return new(409, "role_code_taken");
        if (!result.Succeeded) return new(400, "role_code_invalid");
        await Record(caller, "role.created", 201, "Role", Guid.Parse(role.Id), "Tạo vai trò", new { code = role.Name, role.DisplayName });
        return new(201, Body: new RoleItem(role.Id, role.Name, role.DisplayName, Version(role)), Location: $"/api/v1/roles/{role.Id}");
    });

    private Guid Version(object entity) => (Guid)db.Entry(entity).Property("Version").CurrentValue!;

    public Task<Outcome> RenameRole(Caller caller, string id, RoleRename input) => Write(caller, Permissions.RoleUpdate, async _ =>
    {
        var role = await db.Roles.SingleOrDefaultAsync(r => r.Id == id);
        if (role is null) return NotFound;
        if (Version(role) != input.Version) return Stale;
        string before = role.DisplayName, after = input.DisplayName!.Trim();
        if (before == after) return Saved;
        role.DisplayName = after;
        await db.SaveChangesAsync();
        await Record(caller, "role.updated", 204, "Role", Guid.Parse(id), "Sửa tên hiển thị vai trò",
            new { displayName = new { before, after } });
        return Saved;
    });

    public async Task<Outcome> Matrix(Authority me, string id)
    {
        var role = (await Rights(db.Roles.Where(r => r.Id == id), CancellationToken.None)).SingleOrDefault();
        var item = await Items(db.Roles.Where(r => r.Id == id)).SingleOrDefaultAsync();
        if (role is null || item is null) return NotFound;
        string? blocked = me.MatrixBlock(role, []);
        return new(200, Body: new RoleMatrix(id, role.Keys, item.Version,
            Permissions.All.Select(p => p.Key).Where(k => me.Delegate(k).Everywhere).ToArray(), blocked is null, blocked));
    }

    public Task<Outcome> SaveMatrix(Caller caller, string id, MatrixInput input) => Write(caller, Permissions.MatrixUpdate, async me =>
    {
        var role = await db.Roles.SingleOrDefaultAsync(r => r.Id == id);
        if (role is null) return NotFound;
        var rights = (await Rights(db.Roles.Where(r => r.Id == id), CancellationToken.None)).Single();
        string[] next = Permissions.Sort(input.PermissionKeys!.Select(k => k!));
        if (me.MatrixBlock(rights, next) is { } blocked) return new(403, blocked);
        if (Version(role) != input.Version) return Stale;
        string[] added = next.Except(rights.Keys).ToArray(), removed = rights.Keys.Except(next).ToArray();
        if (added.Length + removed.Length == 0) return Saved;

        int before = await RootLevel();
        db.RoleClaims.RemoveRange(await Claims.Where(c => c.RoleId == id && removed.Contains(c.ClaimValue!)).ToArrayAsync());
        db.RoleClaims.AddRange(added.Select(k => new IdentityRoleClaim<string> { RoleId = id, ClaimType = "permission", ClaimValue = k }));
        role.ConcurrencyStamp = Guid.NewGuid().ToString(); // Đưa vai trò vào trạng thái Modified để sinh Version mới.
        await db.SaveChangesAsync();
        if (await RootLevel() < before) return new(409, "last_global_admin");
        await Record(caller, "role.permissions.updated", 204, "Role", Guid.Parse(id), "Thay đổi quyền của vai trò", new { added, removed });
        return Saved;
    });

    public async Task<Outcome> BranchVersion(Authority me, Guid id)
    {
        var version = await db.Branches.Where(b => b.Id == id).Select(b => (Guid?)EF.Property<Guid>(b, "Version")).SingleOrDefaultAsync();
        return version is { } value && me.Execute(Permissions.BranchUpdate).Includes(id) ? new(200, Body: new EditVersion(value)) : NotFound;
    }

    public Task<Outcome> RenameBranch(Caller caller, Guid id, BranchRename input) => Write(caller, Permissions.BranchUpdate, async me =>
    {
        var branch = await db.Branches.SingleOrDefaultAsync(b => b.Id == id);
        if (branch is null || !me.Execute(Permissions.BranchUpdate).Includes(id)) return NotFound;
        if (Version(branch) != input.Version) return Stale;
        string before = branch.Name, after = input.Name!.Trim();
        if (before == after) return Saved;
        branch.Name = after;
        await db.SaveChangesAsync();
        await Record(caller, "branch.renamed", 204, "Branch", id, "Đổi tên chi nhánh", new { name = new { before, after } }, id);
        return Saved;
    });
}
