using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Alerts;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class AlertsController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAlertAggregatorService _aggregator;
    private readonly ICurrentUserService _currentUser;

    public AlertsController(IVarnaiOneDbContext db, IAlertAggregatorService aggregator, ICurrentUserService currentUser)
    {
        _db = db;
        _aggregator = aggregator;
        _currentUser = currentUser;
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<ApiResponse<object>>> GetUpcoming([FromQuery] int days = 30, CancellationToken ct = default)
    {
        var alerts = await _aggregator.GetUpcomingAlertsAsync(days, ct);
        return OkData<object>(new
        {
            lookaheadDays = days,
            criticalCount = alerts.Count(a => a.Severity == "critical"),
            warningCount = alerts.Count(a => a.Severity == "warning"),
            totalCount = alerts.Count,
            items = alerts
        });
    }

    [HttpGet("important-dates")]
    public async Task<ActionResult<ApiResponse<object>>> GetImportantDates(CancellationToken ct)
    {
        var items = await _db.ImportantDates.AsNoTracking().Include(d => d.Member)
            .OrderBy(d => d.EventDate)
            .Select(d => new { d.Id, d.Title, d.MemberId, memberName = d.Member != null ? d.Member.Name : null, d.EventDate, d.EventType, d.RemindBeforeDays, d.IsRecurringYearly, d.Notes })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveImportantDateRequest(string Title, Guid? MemberId, DateOnly EventDate, ImportantDateType EventType, int RemindBeforeDays, bool IsRecurringYearly, string? Notes);

    [HttpPost("important-dates")]
    public async Task<ActionResult<ApiResponse<object>>> CreateImportantDate([FromBody] SaveImportantDateRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var d = new ImportantDate
        {
            Title = req.Title.Trim(), MemberId = req.MemberId, EventDate = req.EventDate,
            EventType = req.EventType, RemindBeforeDays = Math.Clamp(req.RemindBeforeDays, 0, 90),
            IsRecurringYearly = req.IsRecurringYearly, Notes = req.Notes?.Trim()
        };
        _db.ImportantDates.Add(d);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { d.Id }, "Important date saved.");
    }

    [HttpPut("important-dates/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateImportantDate(Guid id, [FromBody] SaveImportantDateRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var d = await _db.ImportantDates.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (d is null) return NotFoundData<object>();
        d.Title = req.Title.Trim();
        d.MemberId = req.MemberId;
        d.EventDate = req.EventDate;
        d.EventType = req.EventType;
        d.RemindBeforeDays = Math.Clamp(req.RemindBeforeDays, 0, 90);
        d.IsRecurringYearly = req.IsRecurringYearly;
        d.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { d.Id }, "Important date updated.");
    }

    [HttpDelete("important-dates/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteImportantDate(Guid id, CancellationToken ct)
    {
        var d = await _db.ImportantDates.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (d is null) return NotFoundData<object>();
        _db.ImportantDates.Remove(d);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Important date archived.");
    }

    [HttpGet("reminders")]
    public async Task<ActionResult<ApiResponse<object>>> GetReminders([FromQuery] bool includeCompleted = false, CancellationToken ct = default)
    {
        var query = _db.Reminders.AsNoTracking().AsQueryable();
        if (!includeCompleted) query = query.Where(r => !r.IsCompleted);
        var items = await query.OrderBy(r => r.IsCompleted).ThenBy(r => r.TargetDate).ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveReminderRequest(
        string Title, string? Description, DateOnly TargetDate, int RemindBeforeDays,
        bool IsRecurring, RecurrenceInterval RecurrenceInterval, string Category, Guid? MemberId);

    [HttpPost("reminders")]
    public async Task<ActionResult<ApiResponse<object>>> CreateReminder([FromBody] SaveReminderRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var r = new Reminder
        {
            Title = req.Title.Trim(), Description = req.Description?.Trim(),
            TargetDate = req.TargetDate, RemindBeforeDays = Math.Clamp(req.RemindBeforeDays, 0, 90),
            IsRecurring = req.IsRecurring, RecurrenceInterval = req.RecurrenceInterval,
            Category = string.IsNullOrWhiteSpace(req.Category) ? "General" : req.Category.Trim(),
            SourceModule = "alerts", MemberId = req.MemberId
        };
        _db.Reminders.Add(r);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { r.Id }, "Reminder created.");
    }

    [HttpPut("reminders/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateReminder(Guid id, [FromBody] SaveReminderRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var r = await _db.Reminders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (r is null) return NotFoundData<object>();
        r.Title = req.Title.Trim();
        r.Description = req.Description?.Trim();
        r.TargetDate = req.TargetDate;
        r.RemindBeforeDays = Math.Clamp(req.RemindBeforeDays, 0, 90);
        r.IsRecurring = req.IsRecurring;
        r.RecurrenceInterval = req.RecurrenceInterval;
        r.Category = string.IsNullOrWhiteSpace(req.Category) ? "General" : req.Category.Trim();
        r.MemberId = req.MemberId;
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { r.Id }, "Reminder updated.");
    }

    [HttpDelete("reminders/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteReminder(Guid id, CancellationToken ct)
    {
        var r = await _db.Reminders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (r is null) return NotFoundData<object>();
        _db.Reminders.Remove(r);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Reminder archived.");
    }

    [HttpPost("reminders/{id:guid}/complete")]
    public async Task<ActionResult<ApiResponse<object>>> CompleteReminder(Guid id, CancellationToken ct)
    {
        var r = await _db.Reminders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (r is null) return NotFoundData<object>();

        if (r.IsRecurring && r.RecurrenceInterval != RecurrenceInterval.None)
        {
            r.TargetDate = r.RecurrenceInterval switch
            {
                RecurrenceInterval.Daily => r.TargetDate.AddDays(1),
                RecurrenceInterval.Weekly => r.TargetDate.AddDays(7),
                RecurrenceInterval.Monthly => r.TargetDate.AddMonths(1),
                RecurrenceInterval.Quarterly => r.TargetDate.AddMonths(3),
                RecurrenceInterval.Yearly => r.TargetDate.AddYears(1),
                _ => r.TargetDate
            };
        }
        else
        {
            r.IsCompleted = true;
            r.CompletedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { r.Id, r.IsCompleted, r.TargetDate }, "Reminder updated.");
    }

    public sealed record RegisterPushTokenRequest(string FcmToken, DevicePlatform DevicePlatform, string? DeviceName);

    [HttpPost("device-tokens")]
    public async Task<ActionResult<ApiResponse<object>>> RegisterDeviceToken([FromBody] RegisterPushTokenRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.FcmToken))
            return BadRequestData<object>("FCM token is required.");

        var userId = _currentUser.UserId ?? "unknown";
        var existing = await _db.DevicePushTokens.FirstOrDefaultAsync(t => t.FcmToken == req.FcmToken && t.UserId == userId, ct);
        if (existing is null)
        {
            existing = new DevicePushToken
            {
                UserId = userId, FcmToken = req.FcmToken.Trim(),
                DevicePlatform = req.DevicePlatform, DeviceName = req.DeviceName?.Trim(),
                IsActive = true, LastSeenAt = DateTime.UtcNow
            };
            _db.DevicePushTokens.Add(existing);
        }
        else
        {
            existing.LastSeenAt = DateTime.UtcNow;
            existing.IsActive = true;
            existing.DeviceName = req.DeviceName?.Trim() ?? existing.DeviceName;
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { existing.Id }, "Device push token registered.");
    }
}
