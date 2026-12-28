using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Wealth;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/chit-funds")]
[Route("api/v1/chit-funds")]
public sealed class ChitFundsController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public ChitFundsController(IVarnaiOneDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetChitFunds(
        [FromQuery] Guid? familyMemberId,
        CancellationToken ct)
    {
        var query = _db.ChitFunds.AsNoTracking()
            .Include(c => c.FamilyMember)
            .Include(c => c.Payments)
            .AsQueryable();

        if (familyMemberId.HasValue)
            query = query.Where(c => c.FamilyMemberId == familyMemberId.Value);

        var chits = await query
            .OrderBy(c => c.Status)
            .ThenByDescending(c => c.StartDate)
            .ToListAsync(ct);

        var active = chits.Where(c => c.Status == ChitFundStatus.Active).ToList();

        var items = chits.Select(c =>
        {
            var payments = c.Payments.OrderBy(p => p.MonthNumber).ToList();
            var paidMonths = payments.Count(p => p.IsPaid);
            var totalPaid = payments.Where(p => p.IsPaid).Sum(p => p.PaidAmount);
            var totalShareEarned = payments.Where(p => p.IsPaid || p.CallAmount > 0).Sum(p =>
            {
                if (c.ShareMethod == ChitShareMethod.RemainingMembers && c.MyTakenMonthNumber.HasValue && p.MonthNumber >= c.MyTakenMonthNumber.Value)
                    return 0m;
                return p.IsAgentMonth ? 0m : p.ShareAmount;
            });
            var pendingPayable = payments.Where(p => !p.IsPaid).Sum(p => p.PayableAmount);
            var nextDue = payments.FirstOrDefault(p => !p.IsPaid);

            return new
            {
                c.Id,
                c.FamilyMemberId,
                memberName = c.FamilyMember?.Name,
                c.ChitName,
                c.OrganizerName,
                c.OrganizerPhone,
                c.TotalChitValue,
                c.TotalMonths,
                c.MemberCount,
                c.HasAgentMonth,
                c.AgentMonthNumber,
                c.BaseMonthlyAmount,
                c.ShareMethod,
                c.StartDate,
                c.PaymentIntervalMonths,
                c.DueDay,
                c.MyTakenMonthNumber,
                c.MyTakenAmount,
                c.Status,
                c.Notes,
                paidMonths,
                totalPaid,
                totalShareEarned,
                pendingPayable,
                nextDueDate = nextDue?.DueDate,
                nextDueMonth = nextDue?.MonthNumber,
                nextPayableAmount = nextDue?.PayableAmount ?? 0m
            };
        }).ToList();

        return OkData<object>(new
        {
            totalChitValue = active.Sum(c => c.TotalChitValue),
            totalPaid = items.Sum(i => i.totalPaid),
            totalShareEarned = items.Sum(i => i.totalShareEarned),
            totalPendingPayable = items.Where(i => i.Status == ChitFundStatus.Active).Sum(i => i.pendingPayable),
            activeCount = active.Count,
            takenCount = items.Count(i => i.MyTakenMonthNumber.HasValue),
            items
        });
    }

    public sealed record SaveChitFundRequest(
        Guid? FamilyMemberId,
        string ChitName,
        string? OrganizerName,
        string? OrganizerPhone,
        decimal TotalChitValue,
        int TotalMonths,
        int MemberCount,
        bool HasAgentMonth,
        int? AgentMonthNumber,
        decimal? BaseMonthlyAmount,
        ChitShareMethod ShareMethod,
        DateOnly StartDate,
        int DueDay = 5,
        int PaymentIntervalMonths = 1,
        int? MyTakenMonthNumber = null,
        decimal? MyTakenAmount = null,
        ChitFundStatus Status = ChitFundStatus.Active,
        string? Notes = null);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateChitFund(
        [FromBody] SaveChitFundRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ChitName) || req.TotalChitValue <= 0 || req.TotalMonths <= 0 || req.MemberCount <= 0)
            return BadRequestData<object>("Chit name, total value, total months, and member count are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var agentMonth = req.HasAgentMonth
            ? Math.Clamp(req.AgentMonthNumber ?? 1, 1, req.TotalMonths)
            : (int?)null;

        var baseAmount = req.BaseMonthlyAmount is > 0
            ? Math.Round(req.BaseMonthlyAmount.Value, 2)
            : Math.Round(req.TotalChitValue / req.MemberCount, 2);

        var chit = new ChitFund
        {
            FamilyMemberId = req.FamilyMemberId,
            ChitName = req.ChitName.Trim(),
            OrganizerName = req.OrganizerName?.Trim(),
            OrganizerPhone = req.OrganizerPhone?.Trim(),
            TotalChitValue = req.TotalChitValue,
            TotalMonths = req.TotalMonths,
            MemberCount = req.MemberCount,
            HasAgentMonth = req.HasAgentMonth,
            AgentMonthNumber = agentMonth,
            BaseMonthlyAmount = baseAmount,
            ShareMethod = req.ShareMethod,
            StartDate = req.StartDate,
            PaymentIntervalMonths = Math.Clamp(req.PaymentIntervalMonths, 1, 60),
            DueDay = Math.Clamp(req.DueDay, 1, 31),
            MyTakenMonthNumber = req.MyTakenMonthNumber,
            MyTakenAmount = req.MyTakenAmount,
            Status = req.Status,
            Notes = req.Notes?.Trim()
        };

        _db.ChitFunds.Add(chit);

        var generated = new List<ChitFundPayment>();
        for (var m = 1; m <= chit.TotalMonths; m++)
        {
            var isAgent = chit.HasAgentMonth && chit.AgentMonthNumber == m;
            var payment = new ChitFundPayment
            {
                ChitFund = chit,
                MonthNumber = m,
                DueDate = ComputeOccurrenceDueDate(chit.StartDate, (m - 1) * chit.PaymentIntervalMonths, chit.DueDay),
                IsAgentMonth = isAgent,
                WinnerName = isAgent ? (string.IsNullOrWhiteSpace(chit.OrganizerName) ? "Agent" : chit.OrganizerName) : null,
                IsTakenByMe = !isAgent && chit.MyTakenMonthNumber == m,
                CallAmount = 0m,
                PayoutAmount = chit.TotalChitValue,
                EligibleShareCount = 0,
                ShareAmount = 0m,
                PayableAmount = chit.BaseMonthlyAmount,
                PaidAmount = 0m,
                IsPaid = false
            };
            generated.Add(payment);
            _db.ChitFundPayments.Add(payment);
        }

        RecalculateSchedule(chit, generated);
        await _db.SaveChangesAsync(ct);

        return CreatedData<object>(new { chit.Id, chit.ChitName, chit.BaseMonthlyAmount, monthsGenerated = generated.Count }, "Chit fund created.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateChitFund(
        Guid id,
        [FromBody] SaveChitFundRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ChitName) || req.TotalChitValue <= 0 || req.TotalMonths <= 0 || req.MemberCount <= 0)
            return BadRequestData<object>("Chit name, total value, total months, and member count are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var chit = await _db.ChitFunds
            .Include(c => c.Payments)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (chit is null) return NotFoundData<object>("Chit fund not found.");

        chit.FamilyMemberId = req.FamilyMemberId;
        chit.ChitName = req.ChitName.Trim();
        chit.OrganizerName = req.OrganizerName?.Trim();
        chit.OrganizerPhone = req.OrganizerPhone?.Trim();
        chit.TotalChitValue = req.TotalChitValue;
        chit.TotalMonths = req.TotalMonths;
        chit.MemberCount = req.MemberCount;
        chit.HasAgentMonth = req.HasAgentMonth;
        chit.AgentMonthNumber = req.HasAgentMonth ? Math.Clamp(req.AgentMonthNumber ?? 1, 1, req.TotalMonths) : null;
        chit.BaseMonthlyAmount = req.BaseMonthlyAmount is > 0
            ? Math.Round(req.BaseMonthlyAmount.Value, 2)
            : Math.Round(req.TotalChitValue / req.MemberCount, 2);
        chit.ShareMethod = req.ShareMethod;
        chit.StartDate = req.StartDate;
        chit.PaymentIntervalMonths = Math.Clamp(req.PaymentIntervalMonths, 1, 60);
        chit.DueDay = Math.Clamp(req.DueDay, 1, 31);
        chit.MyTakenMonthNumber = req.MyTakenMonthNumber;
        chit.MyTakenAmount = req.MyTakenAmount;
        chit.Status = req.Status;
        if (req.Notes is not null) chit.Notes = req.Notes.Trim();

        // Sync payment count if TotalMonths changed
        var existing = chit.Payments.OrderBy(p => p.MonthNumber).ToList();
        if (existing.Count < chit.TotalMonths)
        {
            for (var m = existing.Count + 1; m <= chit.TotalMonths; m++)
            {
                var p = new ChitFundPayment
                {
                    ChitFund = chit,
                    MonthNumber = m,
                    DueDate = ComputeOccurrenceDueDate(chit.StartDate, (m - 1) * chit.PaymentIntervalMonths, chit.DueDay),
                    PayableAmount = chit.BaseMonthlyAmount
                };
                existing.Add(p);
                _db.ChitFundPayments.Add(p);
            }
        }

        foreach (var p in existing)
        {
            p.DueDate = ComputeOccurrenceDueDate(chit.StartDate, (p.MonthNumber - 1) * chit.PaymentIntervalMonths, chit.DueDay);
            p.IsTakenByMe = chit.MyTakenMonthNumber == p.MonthNumber && !(chit.HasAgentMonth && chit.AgentMonthNumber == p.MonthNumber);
        }

        RecalculateSchedule(chit, existing);
        await _db.SaveChangesAsync(ct);

        return OkData<object>(new { chit.Id }, "Chit fund updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteChitFund(Guid id, CancellationToken ct)
    {
        var chit = await _db.ChitFunds.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (chit is null) return NotFoundData<object>("Chit fund not found.");

        _db.ChitFunds.Remove(chit);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Chit fund removed.");
    }

    [HttpGet("{chitId:guid}/payments")]
    public async Task<ActionResult<ApiResponse<object>>> GetPayments(Guid chitId, CancellationToken ct)
    {
        var chit = await _db.ChitFunds.AsNoTracking()
            .Include(c => c.Payments)
            .FirstOrDefaultAsync(c => c.Id == chitId, ct);
        if (chit is null) return NotFoundData<object>("Chit fund not found.");

        var payments = chit.Payments.OrderBy(p => p.MonthNumber).Select(p =>
        {
            var myShareApplied = !p.IsAgentMonth &&
                (chit.ShareMethod == ChitShareMethod.AllMembers || !chit.MyTakenMonthNumber.HasValue || p.MonthNumber < chit.MyTakenMonthNumber.Value);
            return new
            {
                p.Id,
                p.ChitFundId,
                p.MonthNumber,
                p.DueDate,
                p.IsAgentMonth,
                p.WinnerName,
                p.IsTakenByMe,
                p.CallAmount,
                p.PayoutAmount,
                p.EligibleShareCount,
                p.ShareAmount,
                p.IsShareOverridden,
                myShareApplied = myShareApplied ? p.ShareAmount : 0m,
                p.PayableAmount,
                p.PaidAmount,
                p.PaidDate,
                p.IsPaid,
                p.Notes
            };
        }).ToList();

        return OkData<object>(new
        {
            chitId = chit.Id,
            chit.ChitName,
            chit.ShareMethod,
            chit.MemberCount,
            chit.TotalMonths,
            chit.PaymentIntervalMonths,
            chit.BaseMonthlyAmount,
            chit.TotalChitValue,
            chit.HasAgentMonth,
            chit.AgentMonthNumber,
            chit.MyTakenMonthNumber,
            totalCallAmount = payments.Sum(p => p.CallAmount),
            totalShareEarned = payments.Sum(p => p.myShareApplied),
            totalPaid = payments.Where(p => p.IsPaid).Sum(p => p.PaidAmount),
            totalPending = payments.Where(p => !p.IsPaid).Sum(p => p.PayableAmount),
            items = payments
        });
    }

    public sealed record UpdatePaymentRequest(
        DateOnly DueDate,
        string? WinnerName,
        bool IsTakenByMe,
        decimal CallAmount,
        bool OverrideShare,
        decimal? ManualShareAmount,
        decimal? PaidAmount,
        DateOnly? PaidDate,
        bool IsPaid,
        string? Notes);

    [HttpPut("payments/{paymentId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdatePayment(
        Guid paymentId,
        [FromBody] UpdatePaymentRequest req,
        CancellationToken ct)
    {
        var payment = await _db.ChitFundPayments
            .Include(p => p.ChitFund)
            .ThenInclude(c => c.Payments)
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct);
        if (payment is null) return NotFoundData<object>("Chit payment occurrence not found.");

        var chit = payment.ChitFund;
        var allPayments = chit.Payments.OrderBy(p => p.MonthNumber).ToList();

        payment.DueDate = req.DueDate;
        payment.WinnerName = req.WinnerName?.Trim();
        payment.CallAmount = payment.IsAgentMonth ? 0m : Math.Max(0m, req.CallAmount);
        payment.IsShareOverridden = !payment.IsAgentMonth && req.OverrideShare;
        if (payment.IsShareOverridden && req.ManualShareAmount.HasValue)
            payment.ShareAmount = Math.Max(0m, req.ManualShareAmount.Value);

        if (!payment.IsAgentMonth && req.IsTakenByMe)
        {
            foreach (var p in allPayments)
                p.IsTakenByMe = p.Id == payment.Id;
            chit.MyTakenMonthNumber = payment.MonthNumber;
            chit.MyTakenAmount = Math.Max(0m, chit.TotalChitValue - payment.CallAmount);
            if (string.IsNullOrWhiteSpace(payment.WinnerName))
                payment.WinnerName = "Self";
        }
        else if (payment.IsTakenByMe && !req.IsTakenByMe)
        {
            payment.IsTakenByMe = false;
            if (chit.MyTakenMonthNumber == payment.MonthNumber)
            {
                chit.MyTakenMonthNumber = null;
                chit.MyTakenAmount = null;
            }
        }

        // Recalculate shares & payables across the whole chit (critical for RemainingMembers mode!)
        RecalculateSchedule(chit, allPayments);

        payment.IsPaid = req.IsPaid;
        if (req.IsPaid)
        {
            payment.PaidAmount = req.PaidAmount is > 0 ? req.PaidAmount.Value : payment.PayableAmount;
            payment.PaidDate = req.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        }
        else
        {
            payment.PaidAmount = Math.Max(0m, req.PaidAmount ?? 0m);
            payment.PaidDate = req.PaidDate;
        }
        payment.Notes = req.Notes?.Trim();

        // Mark chit Completed automatically when all months are paid
        if (allPayments.Count > 0 && allPayments.All(p => p.IsPaid))
            chit.Status = ChitFundStatus.Completed;
        else if (chit.Status == ChitFundStatus.Completed)
            chit.Status = ChitFundStatus.Active;

        await _db.SaveChangesAsync(ct);

        return OkData<object>(new
        {
            payment.Id,
            payment.EligibleShareCount,
            payment.ShareAmount,
            payment.PayableAmount,
            payment.PaidAmount,
            payment.IsPaid,
            chit.MyTakenMonthNumber,
            chit.Status
        }, "Chit month updated.");
    }

    public sealed record ToggleChitPaidRequest(DateOnly? PaidDate = null);

    [HttpPost("payments/{paymentId:guid}/toggle-paid")]
    public async Task<ActionResult<ApiResponse<object>>> TogglePaymentPaid(
        Guid paymentId,
        [FromBody] ToggleChitPaidRequest? req,
        CancellationToken ct)
    {
        var payment = await _db.ChitFundPayments
            .Include(p => p.ChitFund)
            .ThenInclude(c => c.Payments)
            .FirstOrDefaultAsync(p => p.Id == paymentId, ct);
        if (payment is null) return NotFoundData<object>("Chit payment occurrence not found.");

        if (payment.IsPaid)
        {
            payment.IsPaid = false;
            payment.PaidAmount = 0m;
            payment.PaidDate = null;
        }
        else
        {
            payment.IsPaid = true;
            payment.PaidAmount = payment.PayableAmount;
            payment.PaidDate = req?.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        }

        var chit = payment.ChitFund;
        var all = chit.Payments.ToList();
        if (all.Count > 0 && all.All(p => p.IsPaid))
            chit.Status = ChitFundStatus.Completed;
        else if (chit.Status == ChitFundStatus.Completed)
            chit.Status = ChitFundStatus.Active;

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new
        {
            payment.Id,
            payment.IsPaid,
            payment.PaidAmount,
            payment.PaidDate,
            chit.Status
        }, "Payment status updated.");
    }

    /// <summary>
    /// Authoritative local chit calculator:
    /// - Agent month: CallAmount = 0, EligibleShareCount = 0, ShareAmount = 0, Payable = BaseMonthlyAmount.
    /// - AllMembers mode: CallAmount split equally across ALL MemberCount members.
    /// - RemainingMembers mode: For k-th non-agent month (1-based), k members have now taken including this month's winner,
    ///   so CallAmount splits across (MemberCount - k) remaining members who have NOT taken yet.
    ///   Example (₹1,00,000 / 11 months / 1 agent month / 10 members):
    ///     1st non-agent call -> CallAmount ÷ 9 remaining members
    ///     2nd non-agent call -> CallAmount ÷ 8 remaining members
    ///     ...
    ///     10th non-agent call -> 0 remaining -> no call discount (full base payable)
    /// </summary>
    private static void RecalculateSchedule(ChitFund chit, List<ChitFundPayment> orderedPayments)
    {
        var nonAgentIndex = 0;

        foreach (var p in orderedPayments.OrderBy(x => x.MonthNumber))
        {
            p.IsAgentMonth = chit.HasAgentMonth && chit.AgentMonthNumber == p.MonthNumber;

            if (p.IsAgentMonth)
            {
                p.CallAmount = 0m;
                p.PayoutAmount = chit.TotalChitValue;
                p.EligibleShareCount = 0;
                p.ShareAmount = 0m;
                p.IsShareOverridden = false;
                p.PayableAmount = chit.BaseMonthlyAmount;
                continue;
            }

            nonAgentIndex++;

            var eligibleCount = chit.ShareMethod == ChitShareMethod.AllMembers
                ? Math.Max(0, chit.MemberCount)
                : Math.Max(0, chit.MemberCount - nonAgentIndex);

            p.EligibleShareCount = eligibleCount;
            p.PayoutAmount = Math.Max(0m, chit.TotalChitValue - p.CallAmount);

            if (!p.IsShareOverridden)
            {
                p.ShareAmount = eligibleCount > 0 && p.CallAmount > 0
                    ? Math.Round(p.CallAmount / eligibleCount, 2)
                    : 0m;
            }

            var getsDiscount = chit.ShareMethod == ChitShareMethod.AllMembers
                || !chit.MyTakenMonthNumber.HasValue
                || p.MonthNumber < chit.MyTakenMonthNumber.Value;

            p.PayableAmount = getsDiscount
                ? Math.Max(0m, chit.BaseMonthlyAmount - p.ShareAmount)
                : chit.BaseMonthlyAmount;
        }
    }

    private static DateOnly ComputeOccurrenceDueDate(DateOnly startDate, int monthOffset, int dueDay)
    {
        var target = new DateOnly(startDate.Year, startDate.Month, 1).AddMonths(monthOffset);
        var day = Math.Clamp(dueDay, 1, DateTime.DaysInMonth(target.Year, target.Month));
        return new DateOnly(target.Year, target.Month, day);
    }
}
