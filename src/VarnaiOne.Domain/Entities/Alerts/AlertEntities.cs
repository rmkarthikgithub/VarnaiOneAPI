using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Alerts;

public sealed class ImportantDate : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public Guid? MemberId { get; set; }
    public FamilyMember? Member { get; set; }

    public DateOnly EventDate { get; set; }
    public ImportantDateType EventType { get; set; } = ImportantDateType.Custom;
    public int RemindBeforeDays { get; set; } = 7;
    public bool IsRecurringYearly { get; set; } = true;
    public string? Notes { get; set; }
}

public sealed class Reminder : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly TargetDate { get; set; }
    public int RemindBeforeDays { get; set; } = 3;
    public bool IsRecurring { get; set; }
    public RecurrenceInterval RecurrenceInterval { get; set; } = RecurrenceInterval.None;
    public string Category { get; set; } = "General";
    public string? SourceModule { get; set; }
    public Guid? SourceEntityId { get; set; }

    public Guid? MemberId { get; set; }
    public FamilyMember? Member { get; set; }

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? LastNotifiedAt { get; set; }
}

public sealed class DevicePushToken : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public DevicePlatform DevicePlatform { get; set; } = DevicePlatform.Android;
    public string FcmToken { get; set; } = string.Empty;
    public string? DeviceName { get; set; }
    public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
