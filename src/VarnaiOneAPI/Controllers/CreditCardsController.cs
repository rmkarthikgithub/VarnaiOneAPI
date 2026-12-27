using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Loans;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/credit-cards")]
[Route("api/v1/credit-cards")]
public sealed class CreditCardsController : BaseApiController
{
    private const long MaxBillPdfBytes = 10 * 1024 * 1024; // 10 MB

    private readonly IVarnaiOneDbContext _db;
    private readonly ICreditCardBillParser _billParser;
    private readonly IAuditLogService _audit;

    public CreditCardsController(
        IVarnaiOneDbContext db,
        ICreditCardBillParser billParser,
        IAuditLogService audit)
    {
        _db = db;
        _billParser = billParser;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetCreditCards(
        [FromQuery] Guid? familyMemberId,
        CancellationToken ct)
    {
        var query = _db.CreditCards.AsNoTracking()
            .Include(c => c.FamilyMember)
            .Include(c => c.Statements.OrderByDescending(s => s.StatementDate).Take(1))
            .AsQueryable();

        if (familyMemberId.HasValue)
            query = query.Where(c => c.FamilyMemberId == familyMemberId.Value);

        var cards = await query
            .OrderBy(c => c.Status)
            .ThenBy(c => c.CurrentDueDate ?? DateOnly.MaxValue)
            .ThenBy(c => c.BankName)
            .ToListAsync(ct);

        var active = cards.Where(c => c.Status == CreditCardStatus.Active).ToList();
        var totalLimit = active.Sum(c => c.CreditLimit);
        var totalOutstanding = active.Sum(c => c.TotalOutstanding);

        var items = cards.Select(c =>
        {
            var latest = c.Statements.OrderByDescending(s => s.StatementDate).FirstOrDefault();
            return new
            {
                c.Id,
                c.FamilyMemberId,
                memberName = c.FamilyMember?.Name,
                c.BankName,
                c.CardName,
                c.CardLast4,
                maskedNumber = string.IsNullOrWhiteSpace(c.CardLast4) ? "XXXX-XXXX" : $"XXXX-{c.CardLast4}",
                c.CreditLimit,
                availableCredit = Math.Max(0m, c.CreditLimit - c.TotalOutstanding),
                utilizationPercent = c.CreditLimit > 0 ? Math.Round((c.TotalOutstanding / c.CreditLimit) * 100m, 1) : 0m,
                c.StatementDay,
                c.DueDay,
                c.TotalOutstanding,
                c.MonthlyEmiAmount,
                c.MinimumAmountDue,
                c.CurrentDueDate,
                nextDueDate = c.CurrentDueDate ?? ComputeNextDueDate(c.DueDay),
                c.LastStatementDate,
                c.RewardPoints,
                c.Status,
                hasNotes = !string.IsNullOrEmpty(c.Notes),
                latestStatement = latest is null ? null : new
                {
                    latest.Id,
                    latest.StatementDate,
                    latest.PaymentDueDate,
                    latest.TotalAmountDue,
                    latest.MinimumAmountDue,
                    latest.MonthlyEmiAmount,
                    latest.PaidAmount,
                    latest.Status,
                    isMinimumPaid = latest.Status is CreditCardStatementStatus.MinimumPaid or CreditCardStatementStatus.Paid
                        || (latest.MinimumAmountDue > 0 && latest.PaidAmount >= latest.MinimumAmountDue),
                    isBillPaid = latest.Status == CreditCardStatementStatus.Paid,
                    latest.SourceFileName
                }
            };
        });

        return OkData<object>(new
        {
            totalOutstanding,
            totalMonthlyEmi = active.Sum(c => c.MonthlyEmiAmount),
            totalMinimumDue = active.Sum(c => c.MinimumAmountDue),
            totalCreditLimit = totalLimit,
            utilizationPercent = totalLimit > 0 ? Math.Round((totalOutstanding / totalLimit) * 100m, 1) : 0m,
            activeCount = active.Count,
            items
        });
    }

    public sealed record SaveCreditCardRequest(
        Guid? FamilyMemberId,
        string BankName,
        string CardName,
        string? CardLast4,
        decimal CreditLimit,
        int StatementDay,
        int DueDay,
        decimal TotalOutstanding,
        decimal MonthlyEmiAmount,
        decimal MinimumAmountDue,
        DateOnly? CurrentDueDate,
        DateOnly? LastStatementDate,
        int? RewardPoints,
        CreditCardStatus Status = CreditCardStatus.Active,
        string? Notes = null);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateCreditCard(
        [FromBody] SaveCreditCardRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.BankName) || string.IsNullOrWhiteSpace(req.CardName))
            return BadRequestData<object>("Bank name and card name are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var card = new CreditCard
        {
            FamilyMemberId = req.FamilyMemberId,
            BankName = req.BankName.Trim(),
            CardName = req.CardName.Trim(),
            CardLast4 = ExtractLast4(req.CardLast4),
            CreditLimit = Math.Max(0m, req.CreditLimit),
            StatementDay = Math.Clamp(req.StatementDay, 1, 31),
            DueDay = Math.Clamp(req.DueDay, 1, 31),
            TotalOutstanding = Math.Max(0m, req.TotalOutstanding),
            MonthlyEmiAmount = Math.Max(0m, req.MonthlyEmiAmount),
            MinimumAmountDue = Math.Max(0m, req.MinimumAmountDue),
            CurrentDueDate = req.CurrentDueDate,
            LastStatementDate = req.LastStatementDate,
            RewardPoints = req.RewardPoints,
            Status = req.Status,
            Notes = req.Notes?.Trim()
        };

        _db.CreditCards.Add(card);
        await _db.SaveChangesAsync(ct);

        return CreatedData<object>(new { card.Id, card.BankName, card.CardName, card.CardLast4 }, "Credit card added.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateCreditCard(
        Guid id,
        [FromBody] SaveCreditCardRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.BankName) || string.IsNullOrWhiteSpace(req.CardName))
            return BadRequestData<object>("Bank name and card name are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var card = await _db.CreditCards.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (card is null) return NotFoundData<object>("Credit card not found.");

        card.FamilyMemberId = req.FamilyMemberId;
        card.BankName = req.BankName.Trim();
        card.CardName = req.CardName.Trim();
        if (req.CardLast4 is not null) card.CardLast4 = ExtractLast4(req.CardLast4);
        card.CreditLimit = Math.Max(0m, req.CreditLimit);
        card.StatementDay = Math.Clamp(req.StatementDay, 1, 31);
        card.DueDay = Math.Clamp(req.DueDay, 1, 31);
        card.TotalOutstanding = Math.Max(0m, req.TotalOutstanding);
        card.MonthlyEmiAmount = Math.Max(0m, req.MonthlyEmiAmount);
        card.MinimumAmountDue = Math.Max(0m, req.MinimumAmountDue);
        card.CurrentDueDate = req.CurrentDueDate;
        card.LastStatementDate = req.LastStatementDate;
        card.RewardPoints = req.RewardPoints;
        card.Status = req.Status;
        if (req.Notes is not null) card.Notes = req.Notes.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { card.Id }, "Credit card updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCreditCard(Guid id, CancellationToken ct)
    {
        var card = await _db.CreditCards.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (card is null) return NotFoundData<object>("Credit card not found.");

        _db.CreditCards.Remove(card);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Credit card archived.");
    }

    [HttpPost("{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealNotes(Guid id, CancellationToken ct)
    {
        var card = await _db.CreditCards.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        if (card is null) return NotFoundData<object>("Credit card not found.");

        await _audit.LogAsync(AuditAction.Reveal, "credit-cards", nameof(CreditCard), id.ToString(), cancellationToken: ct);
        return OkData<object>(new { card.Id, card.Notes });
    }

    // ─── Statements History ────────────────────────────────────────────────────
    [HttpGet("{cardId:guid}/statements")]
    public async Task<ActionResult<ApiResponse<object>>> GetStatements(Guid cardId, CancellationToken ct)
    {
        var cardExists = await _db.CreditCards.AnyAsync(c => c.Id == cardId, ct);
        if (!cardExists) return NotFoundData<object>("Credit card not found.");

        var rows = await _db.CreditCardStatements.AsNoTracking()
            .Where(s => s.CreditCardId == cardId)
            .OrderByDescending(s => s.StatementDate)
            .Select(s => new
            {
                s.Id,
                s.CreditCardId,
                s.StatementDate,
                s.BillingPeriodStart,
                s.BillingPeriodEnd,
                s.PaymentDueDate,
                s.TotalAmountDue,
                s.MinimumAmountDue,
                s.MonthlyEmiAmount,
                s.PaidAmount,
                remainingAmount = Math.Max(0m, s.TotalAmountDue - s.PaidAmount),
                s.PaidDate,
                s.CreditLimitSnapshot,
                s.AvailableCreditSnapshot,
                s.Status,
                isMinimumPaid = s.Status == CreditCardStatementStatus.MinimumPaid
                    || s.Status == CreditCardStatementStatus.Paid
                    || (s.MinimumAmountDue > 0 && s.PaidAmount >= s.MinimumAmountDue),
                isBillPaid = s.Status == CreditCardStatementStatus.Paid,
                s.SourceFileName,
                s.ParsedSummaryJson,
                s.Notes
            })
            .ToListAsync(ct);

        return OkData<object>(rows);
    }

    public sealed record SaveStatementRequest(
        DateOnly StatementDate,
        DateOnly? BillingPeriodStart,
        DateOnly? BillingPeriodEnd,
        DateOnly? PaymentDueDate,
        decimal TotalAmountDue,
        decimal MinimumAmountDue,
        decimal MonthlyEmiAmount,
        decimal? CreditLimitSnapshot = null,
        decimal? AvailableCreditSnapshot = null,
        string? SourceFileName = null,
        IReadOnlyList<ParsedCreditCardEmiItem>? EmiItems = null,
        string? Notes = null,
        bool UpdateCardSnapshot = true,
        bool? IsBillPaid = null,
        bool? IsMinimumPaid = null,
        decimal? PaidAmount = null,
        DateOnly? PaidDate = null);

    [HttpPost("{cardId:guid}/statements")]
    public async Task<ActionResult<ApiResponse<object>>> CreateStatement(
        Guid cardId,
        [FromBody] SaveStatementRequest req,
        CancellationToken ct)
    {
        var card = await _db.CreditCards.FirstOrDefaultAsync(c => c.Id == cardId, ct);
        if (card is null) return NotFoundData<object>("Credit card not found.");

        var totalDue = Math.Max(0m, req.TotalAmountDue);
        var minDue = Math.Max(0m, req.MinimumAmountDue);
        var dueDate = req.PaymentDueDate ?? ComputeDueDateForStatement(req.StatementDate, card.DueDay);

        var (status, paidAmount, paidDate) = ResolveInitialStatus(totalDue, minDue, req.IsBillPaid, req.IsMinimumPaid, req.PaidAmount, req.PaidDate);

        var summaryJson = req.EmiItems is { Count: > 0 }
            ? JsonSerializer.Serialize(new { emiItems = req.EmiItems })
            : null;

        var stmt = new CreditCardStatement
        {
            CreditCardId = cardId,
            StatementDate = req.StatementDate,
            BillingPeriodStart = req.BillingPeriodStart,
            BillingPeriodEnd = req.BillingPeriodEnd,
            PaymentDueDate = dueDate,
            TotalAmountDue = totalDue,
            MinimumAmountDue = minDue,
            MonthlyEmiAmount = Math.Max(0m, req.MonthlyEmiAmount),
            PaidAmount = paidAmount,
            PaidDate = paidDate,
            CreditLimitSnapshot = req.CreditLimitSnapshot,
            AvailableCreditSnapshot = req.AvailableCreditSnapshot,
            Status = status,
            SourceFileName = req.SourceFileName?.Trim(),
            ParsedSummaryJson = summaryJson,
            Notes = req.Notes?.Trim()
        };

        _db.CreditCardStatements.Add(stmt);

        if (req.UpdateCardSnapshot && (card.LastStatementDate is null || req.StatementDate >= card.LastStatementDate))
        {
            card.TotalOutstanding = Math.Max(0m, totalDue - paidAmount);
            card.MinimumAmountDue = status is CreditCardStatementStatus.Paid or CreditCardStatementStatus.MinimumPaid
                ? 0m
                : Math.Max(0m, minDue - paidAmount);
            card.MonthlyEmiAmount = Math.Max(0m, req.MonthlyEmiAmount);
            card.LastStatementDate = req.StatementDate;
            card.CurrentDueDate = dueDate;
            if (req.CreditLimitSnapshot is > 0)
                card.CreditLimit = req.CreditLimitSnapshot.Value;
        }

        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { stmt.Id, stmt.PaymentDueDate, stmt.Status, card.TotalOutstanding, card.MinimumAmountDue, card.MonthlyEmiAmount }, "Monthly bill saved.");
    }

    [HttpPut("statements/{statementId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateStatement(
        Guid statementId,
        [FromBody] SaveStatementRequest req,
        CancellationToken ct)
    {
        var stmt = await _db.CreditCardStatements
            .Include(s => s.CreditCard)
            .FirstOrDefaultAsync(s => s.Id == statementId, ct);
        if (stmt is null) return NotFoundData<object>("Statement not found.");

        var totalDue = Math.Max(0m, req.TotalAmountDue);
        var minDue = Math.Max(0m, req.MinimumAmountDue);
        var dueDate = req.PaymentDueDate ?? ComputeDueDateForStatement(req.StatementDate, stmt.CreditCard.DueDay);

        stmt.StatementDate = req.StatementDate;
        stmt.BillingPeriodStart = req.BillingPeriodStart;
        stmt.BillingPeriodEnd = req.BillingPeriodEnd;
        stmt.PaymentDueDate = dueDate;
        stmt.TotalAmountDue = totalDue;
        stmt.MinimumAmountDue = minDue;
        stmt.MonthlyEmiAmount = Math.Max(0m, req.MonthlyEmiAmount);
        if (req.CreditLimitSnapshot.HasValue) stmt.CreditLimitSnapshot = req.CreditLimitSnapshot;
        if (req.AvailableCreditSnapshot.HasValue) stmt.AvailableCreditSnapshot = req.AvailableCreditSnapshot;
        if (req.Notes is not null) stmt.Notes = req.Notes.Trim();

        if (req.IsBillPaid.HasValue || req.IsMinimumPaid.HasValue || req.PaidAmount.HasValue)
        {
            var (status, paidAmount, paidDate) = ResolveInitialStatus(totalDue, minDue, req.IsBillPaid, req.IsMinimumPaid, req.PaidAmount ?? stmt.PaidAmount, req.PaidDate ?? stmt.PaidDate);
            stmt.Status = status;
            stmt.PaidAmount = paidAmount;
            stmt.PaidDate = paidDate;
        }

        await _db.SaveChangesAsync(ct);
        await RecalculateCardSnapshotAsync(stmt.CreditCard, ct);

        return OkData<object>(new { stmt.Id, stmt.Status, stmt.PaidAmount, cardOutstanding = stmt.CreditCard.TotalOutstanding }, "Monthly bill updated.");
    }

    public sealed record ToggleStatementStatusRequest(string Action, DateOnly? PaidDate = null);

    [HttpPost("statements/{statementId:guid}/toggle-status")]
    public async Task<ActionResult<ApiResponse<object>>> ToggleStatementStatus(
        Guid statementId,
        [FromBody] ToggleStatementStatusRequest req,
        CancellationToken ct)
    {
        var stmt = await _db.CreditCardStatements
            .Include(s => s.CreditCard)
            .FirstOrDefaultAsync(s => s.Id == statementId, ct);
        if (stmt is null) return NotFoundData<object>("Statement not found.");

        var today = req.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var action = req.Action?.Trim().ToLowerInvariant();

        if (action == "toggle_paid")
        {
            if (stmt.Status == CreditCardStatementStatus.Paid)
            {
                stmt.Status = CreditCardStatementStatus.Unpaid;
                stmt.PaidAmount = 0m;
                stmt.PaidDate = null;
            }
            else
            {
                stmt.Status = CreditCardStatementStatus.Paid;
                stmt.PaidAmount = stmt.TotalAmountDue;
                stmt.PaidDate = today;
            }
        }
        else if (action == "toggle_min_paid")
        {
            var minAlreadyPaid = stmt.Status is CreditCardStatementStatus.MinimumPaid or CreditCardStatementStatus.Paid
                || (stmt.MinimumAmountDue > 0 && stmt.PaidAmount >= stmt.MinimumAmountDue);

            if (minAlreadyPaid)
            {
                stmt.Status = CreditCardStatementStatus.Unpaid;
                stmt.PaidAmount = 0m;
                stmt.PaidDate = null;
            }
            else
            {
                stmt.PaidAmount = stmt.MinimumAmountDue;
                stmt.PaidDate = today;
                stmt.Status = stmt.TotalAmountDue > 0 && stmt.MinimumAmountDue >= stmt.TotalAmountDue
                    ? CreditCardStatementStatus.Paid
                    : CreditCardStatementStatus.MinimumPaid;
            }
        }
        else
        {
            return BadRequestData<object>("Action must be 'toggle_paid' or 'toggle_min_paid'.");
        }

        await _db.SaveChangesAsync(ct);
        await RecalculateCardSnapshotAsync(stmt.CreditCard, ct);

        return OkData<object>(new
        {
            stmt.Id,
            stmt.Status,
            stmt.PaidAmount,
            stmt.PaidDate,
            cardOutstanding = stmt.CreditCard.TotalOutstanding
        }, "Bill status updated.");
    }

    public sealed record PayStatementRequest(DateOnly PaidDate, decimal PaidAmount, string? Notes = null);

    [HttpPut("statements/{statementId:guid}/pay")]
    public async Task<ActionResult<ApiResponse<object>>> PayStatement(
        Guid statementId,
        [FromBody] PayStatementRequest req,
        CancellationToken ct)
    {
        if (req.PaidAmount <= 0m)
            return BadRequestData<object>("Paid amount must be greater than zero.");

        var stmt = await _db.CreditCardStatements
            .Include(s => s.CreditCard)
            .FirstOrDefaultAsync(s => s.Id == statementId, ct);
        if (stmt is null) return NotFoundData<object>("Statement not found.");

        var newTotalPaid = stmt.PaidAmount + req.PaidAmount;
        stmt.PaidAmount = newTotalPaid;
        stmt.PaidDate = req.PaidDate;
        if (!string.IsNullOrWhiteSpace(req.Notes))
            stmt.Notes = req.Notes.Trim();

        stmt.Status = newTotalPaid >= stmt.TotalAmountDue
            ? CreditCardStatementStatus.Paid
            : stmt.MinimumAmountDue > 0 && newTotalPaid >= stmt.MinimumAmountDue
                ? CreditCardStatementStatus.MinimumPaid
                : CreditCardStatementStatus.PartialPaid;

        await _db.SaveChangesAsync(ct);
        await RecalculateCardSnapshotAsync(stmt.CreditCard, ct);

        return OkData<object>(new
        {
            stmt.Id,
            stmt.Status,
            stmt.PaidAmount,
            cardOutstanding = stmt.CreditCard.TotalOutstanding
        }, "Payment recorded.");
    }

    [HttpDelete("statements/{statementId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteStatement(Guid statementId, CancellationToken ct)
    {
        var stmt = await _db.CreditCardStatements
            .Include(s => s.CreditCard)
            .FirstOrDefaultAsync(s => s.Id == statementId, ct);
        if (stmt is null) return NotFoundData<object>("Statement not found.");

        var card = stmt.CreditCard;
        _db.CreditCardStatements.Remove(stmt);
        await _db.SaveChangesAsync(ct);
        await RecalculateCardSnapshotAsync(card, ct);
        return OkData<object>(new { statementId }, "Statement removed.");
    }

    private async Task RecalculateCardSnapshotAsync(CreditCard card, CancellationToken ct)
    {
        var latest = await _db.CreditCardStatements.AsNoTracking()
            .Where(s => s.CreditCardId == card.Id)
            .OrderByDescending(s => s.StatementDate)
            .FirstOrDefaultAsync(ct);

        if (latest is null)
        {
            card.TotalOutstanding = 0m;
            card.MinimumAmountDue = 0m;
            card.MonthlyEmiAmount = 0m;
            card.LastStatementDate = null;
            card.CurrentDueDate = ComputeNextDueDate(card.DueDay);
        }
        else
        {
            card.LastStatementDate = latest.StatementDate;
            card.TotalOutstanding = Math.Max(0m, latest.TotalAmountDue - latest.PaidAmount);
            card.MonthlyEmiAmount = latest.MonthlyEmiAmount;
            card.MinimumAmountDue = latest.Status is CreditCardStatementStatus.Paid or CreditCardStatementStatus.MinimumPaid
                ? 0m
                : Math.Max(0m, latest.MinimumAmountDue - latest.PaidAmount);
            card.CurrentDueDate = latest.PaymentDueDate ?? ComputeDueDateForStatement(latest.StatementDate, card.DueDay);
        }

        await _db.SaveChangesAsync(ct);
    }

    private static (CreditCardStatementStatus Status, decimal PaidAmount, DateOnly? PaidDate) ResolveInitialStatus(
        decimal totalDue,
        decimal minDue,
        bool? isBillPaid,
        bool? isMinimumPaid,
        decimal? paidAmount,
        DateOnly? paidDate)
    {
        var today = paidDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        if (isBillPaid == true || totalDue <= 0m)
            return (CreditCardStatementStatus.Paid, Math.Max(totalDue, paidAmount ?? 0m), today);

        if (isMinimumPaid == true)
        {
            var paid = Math.Max(minDue, paidAmount ?? 0m);
            var st = totalDue > 0 && paid >= totalDue
                ? CreditCardStatementStatus.Paid
                : CreditCardStatementStatus.MinimumPaid;
            return (st, paid, today);
        }

        if (paidAmount is > 0m)
        {
            var st = paidAmount.Value >= totalDue
                ? CreditCardStatementStatus.Paid
                : minDue > 0 && paidAmount.Value >= minDue
                    ? CreditCardStatementStatus.MinimumPaid
                    : CreditCardStatementStatus.PartialPaid;
            return (st, paidAmount.Value, today);
        }

        return (CreditCardStatementStatus.Unpaid, 0m, null);
    }

    private static DateOnly ComputeDueDateForStatement(DateOnly statementDate, int dueDay)
    {
        var clampedTarget = statementDate;
        if (dueDay <= statementDate.Day)
            clampedTarget = new DateOnly(statementDate.Year, statementDate.Month, 1).AddMonths(1);

        var day = Math.Clamp(dueDay, 1, DateTime.DaysInMonth(clampedTarget.Year, clampedTarget.Month));
        return new DateOnly(clampedTarget.Year, clampedTarget.Month, day);
    }

    private static DateOnly ComputeNextDueDate(int dueDay)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var target = dueDay >= today.Day
            ? today
            : new DateOnly(today.Year, today.Month, 1).AddMonths(1);
        var day = Math.Clamp(dueDay, 1, DateTime.DaysInMonth(target.Year, target.Month));
        return new DateOnly(target.Year, target.Month, day);
    }

    // ─── PDF Monthly Bill Parser ───────────────────────────────────────────────
    [HttpPost("parse-bill")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxBillPdfBytes)]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> ParseBillPdf(
        [FromForm] IFormFile? file,
        [FromForm] string? password,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequestData<object>("Please upload a monthly credit card bill PDF.");
        if (file.Length > MaxBillPdfBytes)
            return BadRequestData<object>("PDF file exceeds the 10 MB limit.");
        if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequestData<object>("Only .pdf files are supported.");

        await using var stream = file.OpenReadStream();
        var result = await _billParser.ParseAsync(stream, file.FileName, password, ct);

        if (!result.Success)
        {
            if (result.RequiresPassword)
                return UnprocessableEntity(new ApiResponse<object>
                {
                    Success = false,
                    Message = result.ErrorMessage ?? "Password required.",
                    Data = new { requiresPassword = true }
                });
            return BadRequestData<object>(result.ErrorMessage ?? "Unable to parse PDF bill.");
        }

        // Suggest matching existing card by last 4 digits (tenant-scoped via global filter)
        Guid? matchedCardId = null;
        string? matchedCardLabel = null;
        if (!string.IsNullOrWhiteSpace(result.CardLast4))
        {
            var card = await _db.CreditCards.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CardLast4 == result.CardLast4, ct);
            if (card is not null)
            {
                matchedCardId = card.Id;
                matchedCardLabel = $"{card.BankName} {card.CardName} (•••• {card.CardLast4})";
            }
        }

        return OkData<object>(new
        {
            result.DetectedBank,
            result.CardLast4,
            result.StatementDate,
            result.BillingPeriodStart,
            result.BillingPeriodEnd,
            result.PaymentDueDate,
            result.TotalAmountDue,
            result.MinimumAmountDue,
            result.MonthlyEmiTotal,
            result.CreditLimit,
            result.AvailableCredit,
            result.EmiItems,
            result.Warnings,
            result.Confidence,
            result.PageCount,
            result.MatchedLinesPreview,
            sourceFileName = Path.GetFileName(file.FileName),
            matchedCardId,
            matchedCardLabel
        }, "PDF statement parsed successfully. Please review the extracted values before saving.");
    }

    private static string ExtractLast4(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        var digits = new string(raw.Where(char.IsDigit).ToArray());
        return digits.Length <= 4 ? digits : digits[^4..];
    }
}
