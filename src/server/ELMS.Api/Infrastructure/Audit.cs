using Elms.Application;
using Elms.Domain;

namespace Elms.Infrastructure;

public sealed class Audit(ElmsDb db) : IAudit
{
    // Cùng DbContext để lưu cả thay đổi phiên và nhật ký trong một giao dịch.
    public async Task Save(string action, int status, string traceId, string? userId, string resource, CancellationToken ct, Guid? id,
        AuditDetail? detail)
    {
        db.AuditLogs.Add(new AuditEntry
        {
            Action = action, Status = status, OccurredAtUtc = DateTime.UtcNow,
            TraceId = traceId, UserId = userId, Resource = resource, ResourceId = id,
            ResourceKey = id?.ToString(), BranchId = detail?.BranchId, Summary = detail?.Summary, ChangesJson = detail?.ChangesJson
        });
        await db.SaveChangesAsync(ct);
    }
}
