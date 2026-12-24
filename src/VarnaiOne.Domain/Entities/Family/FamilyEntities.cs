using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Family;

public sealed class FamilyMember : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public Gender Gender { get; set; } = Gender.Other;
    public FamilyRelationship Relationship { get; set; } = FamilyRelationship.Other;
    public string? BloodGroup { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsPrimary { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Notes { get; set; }

    public HealthProfile? HealthProfile { get; set; }
    public ICollection<BodyMetric> BodyMetrics { get; set; } = [];
    public ICollection<Career> Careers { get; set; } = [];
    public ICollection<EducationRecord> EducationRecords { get; set; } = [];
}

public sealed class HealthProfile : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public string? Allergies { get; set; }
    public string? ChronicConditions { get; set; }
    public string? Medications { get; set; }
    public string? PrimaryDoctorName { get; set; }
    public string? PrimaryDoctorPhone { get; set; }

    [EncryptedColumn]
    public string? DoctorNotes { get; set; }

    public string? EmergencyNotes { get; set; }
}

public sealed class BodyMetric : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public DateOnly RecordedDate { get; set; }
    public decimal WeightKg { get; set; }
    public decimal HeightCm { get; set; }
    public decimal Bmi { get; set; }
    public DateOnly? NextCheckupDueDate { get; set; }
    public string? Notes { get; set; }
}

public sealed class Career : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public string Occupation { get; set; } = string.Empty;
    public string? CompanyOrBusinessName { get; set; }
    public string? Role { get; set; }
    public string? Location { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; } = true;

    [EncryptedColumn]
    public string? CompensationNotes { get; set; }

    public string? Notes { get; set; }
}

public sealed class EducationRecord : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public string InstitutionName { get; set; } = string.Empty;
    public string GradeOrProgram { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string? RollNumber { get; set; }
    public string? TeacherContactName { get; set; }
    public string? TeacherContactPhone { get; set; }
    public string? ExamScheduleJson { get; set; }
    public DateOnly? TermFeeDueDate { get; set; }
    public decimal? TermFeeAmount { get; set; }
    public string? ReportCardSummary { get; set; }
    public string? Extracurriculars { get; set; }
    public string? Notes { get; set; }
}
