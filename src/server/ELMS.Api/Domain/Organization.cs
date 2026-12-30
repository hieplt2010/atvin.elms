namespace Elms.Domain;

public sealed class Branch
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Code { get; init; }
    public required string Name { get; set; }
}

public sealed class Session
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserId { get; init; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}

public sealed class AuditEntry
{
    public long Id { get; init; }
    public required string Action { get; init; }
    public required int Status { get; init; }
    public required DateTime OccurredAtUtc { get; init; }
    public required string TraceId { get; init; }
    public string? UserId { get; init; }
    public required string Resource { get; init; }
    public Guid? ResourceId { get; init; }
    public string? ResourceKey { get; init; }
    public Guid? BranchId { get; init; }
    public string? Summary { get; init; }
    public string? ChangesJson { get; init; }
}

public enum Scope { None, Global, Branch, Assigned, Customer }
public record Grant(string RoleId, string RoleName, Scope Scope, bool CanRead);
public record BranchGrant(string RoleId, Guid BranchId);
public record Access(Scope Scope, Guid[] BranchIds)
{
    public const string Permission = "branch.read";
    public bool CanRead => Scope is Scope.Global or Scope.Branch;

    public static Access Resolve(Grant[] roles, IEnumerable<BranchGrant> assignments)
    {
        if (roles.Any(r => r.CanRead && r.Scope == Scope.Global))
            return new(Scope.Global, []);
        var allowed = roles.Where(r => r.CanRead && r.Scope == Scope.Branch)
            .Select(r => r.RoleId).ToHashSet();
        if (allowed.Count > 0)
            return new(Scope.Branch, assignments.Where(a => allowed.Contains(a.RoleId))
                .Select(a => a.BranchId).Distinct().ToArray());
        return new(roles.Select(r => r.Scope).FirstOrDefault(s => s is Scope.Assigned or Scope.Customer), []);
    }
}
