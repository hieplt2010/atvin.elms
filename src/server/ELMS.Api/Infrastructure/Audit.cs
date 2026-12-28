using Elms.Application;
using Elms.Domain;

namespace Elms.Infrastructure;

public sealed class Audit(ElmsDb db) : IAudit
{
    // Cùng DbContext để lưu cả thay đổi phiên và nhật ký trong một giao dịch.
    public async Task Save(string action, int status, string traceId, string? userId, string resource, CancellationToken ct, Guid? id)
    {
        db.AuditLogs.Add(new AuditEntry
        {
            Action = action, Status = status, OccurredAtUtc = DateTime.UtcNow,
            TraceId = traceId, UserId = userId, Resource = resource, ResourceId = id
        });
        await db.SaveChangesAsync(ct);
    }
}
