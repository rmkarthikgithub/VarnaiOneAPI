using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Audit;

/// <summary>
/// Immutable append-only audit log recording who created, modified, deleted, exported, or revealed records.
/// Inherits BaseEntity for schema consistency (audit + soft-delete columns), but updates/deletes are blocked in DbContext.
/// </summary>
public sealed class ActivityLog : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public AuditAction Action { get; set; } = AuditAction.Access;
    public string Module { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public string? EntityId { get; set; }
    public string? HttpMethod { get; set; }
    public string? RequestPath { get; set; }
    public int? StatusCode { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? CorrelationId { get; set; }
    public string? ChangedFieldsJson { get; set; }
    public string? MetadataJson { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
