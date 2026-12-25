using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Alerts;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class FamilyController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAuditLogService _audit;

    public FamilyController(IVarnaiOneDbContext db, IAuditLogService audit)
    {
        _db = db;
        _audit = audit;
    }

    // ─── Members ───────────────────────────────────────────────────────────────
    [HttpGet("members")]
    public async Task<ActionResult<ApiResponse<object>>> GetMembers(CancellationToken ct)
    {
        var members = await _db.FamilyMembers.AsNoTracking()
            .OrderByDescending(m => m.IsPrimary)
            .ThenBy(m => m.Name)
            .Select(m => new
            {
                m.Id, m.Name, m.DateOfBirth, m.Gender, m.Relationship,
                m.BloodGroup, m.Phone, m.Email, m.IsPrimary, m.AvatarUrl, m.Notes,
                latestMetric = m.BodyMetrics.OrderByDescending(bm => bm.RecordedDate)
                    .Select(bm => new { bm.RecordedDate, bm.WeightKg, bm.HeightCm, bm.Bmi }).FirstOrDefault()
            })
            .ToListAsync(ct);
        return OkData<object>(members);
    }

    public sealed record SaveMemberRequest(
        string Name, DateOnly? DateOfBirth, Gender Gender, FamilyRelationship Relationship,
        string? BloodGroup, string? Phone, string? Email, bool IsPrimary, string? Notes);

    [HttpPost("members")]
    public async Task<ActionResult<ApiResponse<object>>> CreateMember([FromBody] SaveMemberRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequestData<object>("Member name is required.");

        var member = new FamilyMember
        {
            Name = req.Name.Trim(),
            DateOfBirth = req.DateOfBirth,
            Gender = req.Gender,
            Relationship = req.Relationship,
            BloodGroup = req.BloodGroup?.Trim(),
            Phone = req.Phone?.Trim(),
            Email = req.Email?.Trim(),
            IsPrimary = req.IsPrimary,
            Notes = req.Notes?.Trim()
        };
        _db.FamilyMembers.Add(member);

        // Auto-schedule monthly weight & height checkup reminder for the new member
        _db.Reminders.Add(new Reminder
        {
            Title = $"Monthly Weight & Height Check: {member.Name}",
            Description = "Track growth, weight, and BMI trend for long-term family health.",
            TargetDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)),
            RemindBeforeDays = 3,
            IsRecurring = true,
            RecurrenceInterval = RecurrenceInterval.Monthly,
            Category = "Health Checkup",
            SourceModule = "family",
            SourceEntityId = member.Id,
            MemberId = member.Id
        });

        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { member.Id, member.Name, member.Relationship }, "Family member added.");
    }

    [HttpPut("members/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateMember(Guid id, [FromBody] SaveMemberRequest req, CancellationToken ct)
    {
        var member = await _db.FamilyMembers.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (member is null) return NotFoundData<object>("Family member not found.");

        member.Name = req.Name.Trim();
        member.DateOfBirth = req.DateOfBirth;
        member.Gender = req.Gender;
        member.Relationship = req.Relationship;
        member.BloodGroup = req.BloodGroup?.Trim();
        member.Phone = req.Phone?.Trim();
        member.Email = req.Email?.Trim();
        member.IsPrimary = req.IsPrimary;
        member.Notes = req.Notes?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { member.Id, member.Name }, "Family member updated.");
    }

    [HttpDelete("members/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteMember(Guid id, CancellationToken ct)
    {
        var member = await _db.FamilyMembers.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (member is null) return NotFoundData<object>("Family member not found.");
        _db.FamilyMembers.Remove(member);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Family member archived.");
    }

    // ─── Health Profile ────────────────────────────────────────────────────────
    [HttpGet("members/{memberId:guid}/health-profile")]
    public async Task<ActionResult<ApiResponse<object?>>> GetHealthProfile(Guid memberId, CancellationToken ct)
    {
        var profile = await _db.HealthProfiles.AsNoTracking()
            .FirstOrDefaultAsync(h => h.MemberId == memberId, ct);
        return OkData<object?>(profile is null ? null : new
        {
            profile.Id, profile.MemberId, profile.Allergies, profile.ChronicConditions,
            profile.Medications, profile.PrimaryDoctorName, profile.PrimaryDoctorPhone,
            hasDoctorNotes = !string.IsNullOrEmpty(profile.DoctorNotes),
            profile.EmergencyNotes
        });
    }

    public sealed record SaveHealthProfileRequest(
        string? Allergies, string? ChronicConditions, string? Medications,
        string? PrimaryDoctorName, string? PrimaryDoctorPhone, string? DoctorNotes, string? EmergencyNotes);

    [HttpPut("members/{memberId:guid}/health-profile")]
    public async Task<ActionResult<ApiResponse<object>>> UpsertHealthProfile(Guid memberId, [FromBody] SaveHealthProfileRequest req, CancellationToken ct)
    {
        var memberExists = await _db.FamilyMembers.AnyAsync(m => m.Id == memberId, ct);
        if (!memberExists) return NotFoundData<object>("Family member not found.");

        var profile = await _db.HealthProfiles.FirstOrDefaultAsync(h => h.MemberId == memberId, ct);
        if (profile is null)
        {
            profile = new HealthProfile { MemberId = memberId };
            _db.HealthProfiles.Add(profile);
        }

        profile.Allergies = req.Allergies?.Trim();
        profile.ChronicConditions = req.ChronicConditions?.Trim();
        profile.Medications = req.Medications?.Trim();
        profile.PrimaryDoctorName = req.PrimaryDoctorName?.Trim();
        profile.PrimaryDoctorPhone = req.PrimaryDoctorPhone?.Trim();
        if (req.DoctorNotes is not null) profile.DoctorNotes = req.DoctorNotes.Trim();
        profile.EmergencyNotes = req.EmergencyNotes?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { profile.Id, profile.MemberId }, "Health profile saved.");
    }

    [HttpPost("members/{memberId:guid}/health-profile/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealHealthProfileNotes(Guid memberId, CancellationToken ct)
    {
        var profile = await _db.HealthProfiles.AsNoTracking().FirstOrDefaultAsync(h => h.MemberId == memberId, ct);
        if (profile is null) return NotFoundData<object>("Health profile not found.");
        await _audit.LogAsync(AuditAction.Reveal, "family", nameof(HealthProfile), profile.Id.ToString(), cancellationToken: ct);
        return OkData<object>(new { profile.Id, profile.DoctorNotes });
    }

    // ─── Body Metrics (Auto BMI + Next Monthly Checkup) ────────────────────────
    [HttpGet("body-metrics")]
    public async Task<ActionResult<ApiResponse<object>>> GetBodyMetrics([FromQuery] Guid? memberId, CancellationToken ct)
    {
        var query = _db.BodyMetrics.AsNoTracking().Include(b => b.Member).AsQueryable();
        if (memberId.HasValue) query = query.Where(b => b.MemberId == memberId.Value);

        var items = await query.OrderByDescending(b => b.RecordedDate)
            .Select(b => new { b.Id, b.MemberId, memberName = b.Member.Name, b.RecordedDate, b.WeightKg, b.HeightCm, b.Bmi, b.NextCheckupDueDate, b.Notes })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record CreateBodyMetricRequest(Guid MemberId, DateOnly RecordedDate, decimal WeightKg, decimal HeightCm, string? Notes);

    [HttpPost("body-metrics")]
    public async Task<ActionResult<ApiResponse<object>>> CreateBodyMetric([FromBody] CreateBodyMetricRequest req, CancellationToken ct)
    {
        if (req.WeightKg <= 0 || req.HeightCm <= 0)
            return BadRequestData<object>("Weight and height must be greater than zero.");

        var member = await _db.FamilyMembers.FirstOrDefaultAsync(m => m.Id == req.MemberId, ct);
        if (member is null) return NotFoundData<object>("Family member not found.");

        var heightM = req.HeightCm / 100m;
        var bmi = Math.Round(req.WeightKg / (heightM * heightM), 2);
        var nextDue = req.RecordedDate.AddMonths(1);

        var metric = new BodyMetric
        {
            MemberId = req.MemberId,
            RecordedDate = req.RecordedDate,
            WeightKg = req.WeightKg,
            HeightCm = req.HeightCm,
            Bmi = bmi,
            NextCheckupDueDate = nextDue,
            Notes = req.Notes?.Trim()
        };
        _db.BodyMetrics.Add(metric);

        // Update or schedule the recurring monthly checkup reminder
        var existingReminder = await _db.Reminders
            .FirstOrDefaultAsync(r => r.MemberId == req.MemberId && r.SourceModule == "family" && r.Category == "Health Checkup" && !r.IsCompleted, ct);
        if (existingReminder is not null)
        {
            existingReminder.TargetDate = nextDue;
        }
        else
        {
            _db.Reminders.Add(new Reminder
            {
                Title = $"Monthly Weight & Height Check: {member.Name}",
                TargetDate = nextDue,
                RemindBeforeDays = 3,
                IsRecurring = true,
                RecurrenceInterval = RecurrenceInterval.Monthly,
                Category = "Health Checkup",
                SourceModule = "family",
                SourceEntityId = member.Id,
                MemberId = member.Id
            });
        }

        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { metric.Id, metric.Bmi, metric.NextCheckupDueDate }, "Body metric recorded.");
    }

    [HttpPut("body-metrics/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBodyMetric(Guid id, [FromBody] CreateBodyMetricRequest req, CancellationToken ct)
    {
        if (req.WeightKg <= 0 || req.HeightCm <= 0)
            return BadRequestData<object>("Weight and height must be greater than zero.");
        var metric = await _db.BodyMetrics.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (metric is null) return NotFoundData<object>("Body metric not found.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var heightM = req.HeightCm / 100m;
        metric.MemberId = req.MemberId;
        metric.RecordedDate = req.RecordedDate;
        metric.WeightKg = req.WeightKg;
        metric.HeightCm = req.HeightCm;
        metric.Bmi = Math.Round(req.WeightKg / (heightM * heightM), 2);
        metric.NextCheckupDueDate = req.RecordedDate.AddMonths(1);
        metric.Notes = req.Notes?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { metric.Id, metric.Bmi, metric.NextCheckupDueDate }, "Body metric updated.");
    }

    [HttpDelete("body-metrics/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBodyMetric(Guid id, CancellationToken ct)
    {
        var metric = await _db.BodyMetrics.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (metric is null) return NotFoundData<object>("Body metric not found.");
        _db.BodyMetrics.Remove(metric);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Body metric archived.");
    }

    // ─── Careers ───────────────────────────────────────────────────────────────
    [HttpGet("careers")]
    public async Task<ActionResult<ApiResponse<object>>> GetCareers([FromQuery] Guid? memberId, CancellationToken ct)
    {
        var query = _db.Careers.AsNoTracking().Include(c => c.Member).AsQueryable();
        if (memberId.HasValue) query = query.Where(c => c.MemberId == memberId.Value);

        var items = await query.OrderByDescending(c => c.IsCurrent).ThenByDescending(c => c.StartDate)
            .Select(c => new { c.Id, c.MemberId, memberName = c.Member.Name, c.Occupation, c.CompanyOrBusinessName, c.Role, c.Location, c.StartDate, c.EndDate, c.IsCurrent, c.Notes })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveCareerRequest(Guid MemberId, string Occupation, string? CompanyOrBusinessName, string? Role, string? Location, DateOnly StartDate, DateOnly? EndDate, bool IsCurrent, string? Notes, string? CompensationNotes = null);

    [HttpPost("careers")]
    public async Task<ActionResult<ApiResponse<object>>> CreateCareer([FromBody] SaveCareerRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var item = new Career
        {
            MemberId = req.MemberId, Occupation = req.Occupation.Trim(),
            CompanyOrBusinessName = req.CompanyOrBusinessName?.Trim(), Role = req.Role?.Trim(),
            Location = req.Location?.Trim(), StartDate = req.StartDate, EndDate = req.EndDate,
            IsCurrent = req.IsCurrent, Notes = req.Notes?.Trim(),
            CompensationNotes = req.CompensationNotes?.Trim()
        };
        _db.Careers.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id }, "Career record added.");
    }

    [HttpPut("careers/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateCareer(Guid id, [FromBody] SaveCareerRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var item = await _db.Careers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (item is null) return NotFoundData<object>("Career record not found.");
        item.MemberId = req.MemberId;
        item.Occupation = req.Occupation.Trim();
        item.CompanyOrBusinessName = req.CompanyOrBusinessName?.Trim();
        item.Role = req.Role?.Trim();
        item.Location = req.Location?.Trim();
        item.StartDate = req.StartDate;
        item.EndDate = req.EndDate;
        item.IsCurrent = req.IsCurrent;
        item.Notes = req.Notes?.Trim();
        if (req.CompensationNotes is not null) item.CompensationNotes = req.CompensationNotes.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Career record updated.");
    }

    [HttpPost("careers/{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealCareerCompensation(Guid id, CancellationToken ct)
    {
        var item = await _db.Careers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        if (item is null) return NotFoundData<object>("Career record not found.");
        await _audit.LogAsync(AuditAction.Reveal, "family", nameof(Career), id.ToString(), cancellationToken: ct);
        return OkData<object>(new { item.Id, item.CompensationNotes });
    }

    [HttpDelete("careers/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCareer(Guid id, CancellationToken ct)
    {
        var item = await _db.Careers.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Careers.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Career record removed.");
    }

    // ─── Education ─────────────────────────────────────────────────────────────
    [HttpGet("education")]
    public async Task<ActionResult<ApiResponse<object>>> GetEducation([FromQuery] Guid? memberId, CancellationToken ct)
    {
        var query = _db.EducationRecords.AsNoTracking().Include(e => e.Member).AsQueryable();
        if (memberId.HasValue) query = query.Where(e => e.MemberId == memberId.Value);

        var items = await query.OrderByDescending(e => e.AcademicYear)
            .Select(e => new { e.Id, e.MemberId, memberName = e.Member.Name, e.InstitutionName, e.GradeOrProgram, e.AcademicYear, e.RollNumber, e.TeacherContactName, e.TeacherContactPhone, e.ExamScheduleJson, e.TermFeeDueDate, e.TermFeeAmount, e.ReportCardSummary, e.Extracurriculars, e.Notes })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveEducationRequest(
        Guid MemberId, string InstitutionName, string GradeOrProgram, string AcademicYear,
        string? RollNumber, string? TeacherContactName, string? TeacherContactPhone,
        string? ExamScheduleJson, DateOnly? TermFeeDueDate, decimal? TermFeeAmount,
        string? ReportCardSummary, string? Extracurriculars, string? Notes);

    [HttpPost("education")]
    public async Task<ActionResult<ApiResponse<object>>> CreateEducation([FromBody] SaveEducationRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var item = new EducationRecord
        {
            MemberId = req.MemberId, InstitutionName = req.InstitutionName.Trim(),
            GradeOrProgram = req.GradeOrProgram.Trim(), AcademicYear = req.AcademicYear.Trim(),
            RollNumber = req.RollNumber?.Trim(), TeacherContactName = req.TeacherContactName?.Trim(),
            TeacherContactPhone = req.TeacherContactPhone?.Trim(), ExamScheduleJson = req.ExamScheduleJson,
            TermFeeDueDate = req.TermFeeDueDate, TermFeeAmount = req.TermFeeAmount,
            ReportCardSummary = req.ReportCardSummary?.Trim(), Extracurriculars = req.Extracurriculars?.Trim(),
            Notes = req.Notes?.Trim()
        };
        _db.EducationRecords.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id }, "Education record added.");
    }

    [HttpPut("education/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateEducation(Guid id, [FromBody] SaveEducationRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var item = await _db.EducationRecords.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (item is null) return NotFoundData<object>("Education record not found.");
        item.MemberId = req.MemberId;
        item.InstitutionName = req.InstitutionName.Trim();
        item.GradeOrProgram = req.GradeOrProgram.Trim();
        item.AcademicYear = req.AcademicYear.Trim();
        item.RollNumber = req.RollNumber?.Trim();
        item.TeacherContactName = req.TeacherContactName?.Trim();
        item.TeacherContactPhone = req.TeacherContactPhone?.Trim();
        item.ExamScheduleJson = req.ExamScheduleJson;
        item.TermFeeDueDate = req.TermFeeDueDate;
        item.TermFeeAmount = req.TermFeeAmount;
        item.ReportCardSummary = req.ReportCardSummary?.Trim();
        item.Extracurriculars = req.Extracurriculars?.Trim();
        item.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Education record updated.");
    }

    [HttpDelete("education/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteEducation(Guid id, CancellationToken ct)
    {
        var item = await _db.EducationRecords.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.EducationRecords.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Education record removed.");
    }
}
