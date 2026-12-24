namespace VarnaiOne.Domain.Common;

/// <summary>
/// Tracks creation and modification metadata on every persisted record.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    string CreatedBy { get; set; }
    string? UpdatedBy { get; set; }
}

/// <summary>
/// Enables non-destructive soft deletion so historical family wealth &amp; health records are preserved.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
    string? DeletedBy { get; set; }
}

/// <summary>
/// Enforces tenant/family isolation via EF Core Global Query Filters.
/// </summary>
public interface IFamilyScoped
{
    string FamilyId { get; set; }
}

/// <summary>
/// Base entity inherited by every VarnaiOne table across all 13 schemas.
/// Includes GUID primary key, FamilyId tenant key, audit timestamps/actors,
/// soft-delete flags, and SQL Server rowversion optimistic concurrency token.
/// </summary>
public abstract class BaseEntity : IAuditableEntity, ISoftDeletable, IFamilyScoped
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FamilyId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public byte[] RowVersion { get; set; } = [];
}
