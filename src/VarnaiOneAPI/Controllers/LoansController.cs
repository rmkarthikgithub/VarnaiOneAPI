using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Loans;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class LoansController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IEmiCalculatorService _emiCalculator;
    private readonly IAuditLogService _audit;

    public LoansController(IVarnaiOneDbContext db, IEmiCalculatorService emiCalculator, IAuditLogService audit)
    {
        _db = db;
        _emiCalculator = emiCalculator;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetLoans([FromQuery] Guid? familyMemberId, CancellationToken ct)
    {
        var query = _db.LoanAccounts.AsNoTracking()
            .Include(l => l.FamilyMember)
            .Include(l => l.GoldLoanDetail)
            .AsQueryable();

        if (familyMemberId.HasValue)
            query = query.Where(l => l.FamilyMemberId == familyMemberId.Value);

        var loans = await query
            .OrderBy(l => l.Status).ThenBy(l => l.EmiDueDay)
            .ToListAsync(ct);

        var masked = loans.Select(l => new
        {
            l.Id, l.FamilyMemberId, memberName = l.FamilyMember?.Name,
            l.LoanType, l.LenderName,
            maskedAccountNumber = MaskingHelper.MaskIdentifier(l.AccountNumberLast4),
            l.PrincipalAmount, l.InterestRatePercent, l.InterestType, l.TenureMonths,
            l.EmiAmount, l.EmiDueDay, l.StartDate, l.EndDate, l.OutstandingBalance, l.Status,
            goldLoanDetail = l.GoldLoanDetail is null ? null : new
            {
                l.GoldLoanDetail.PledgedGoldWeightGrams,
                l.GoldLoanDetail.GoldPurity,
                l.GoldLoanDetail.ItemDescription,
                l.GoldLoanDetail.ValuationAmount,
                l.GoldLoanDetail.InterestPaymentFrequency,
                l.GoldLoanDetail.RenewalOrMaturityDate
            }
        });

        return OkData<object>(new
        {
            totalOutstanding = loans.Where(l => l.Status == LoanStatus.Active).Sum(l => l.OutstandingBalance),
            totalMonthlyEmi = loans.Where(l => l.Status == LoanStatus.Active).Sum(l => l.EmiAmount),
            items = masked
        });
    }

    [HttpPost("{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealLoan(Guid id, CancellationToken ct)
    {
        var loan = await _db.LoanAccounts.AsNoTracking().Include(l => l.GoldLoanDetail).FirstOrDefaultAsync(l => l.Id == id, ct);
        if (loan is null) return NotFoundData<object>();

        await _audit.LogAsync(AuditAction.Reveal, "loans", nameof(LoanAccount), id.ToString(), cancellationToken: ct);
        return OkData<object>(new
        {
            loan.Id,
            loan.AccountNumber,
            loan.Notes,
            goldReceiptNumber = loan.GoldLoanDetail?.ReceiptNumber
        });
    }

    public sealed record GoldLoanInput(
        decimal PledgedGoldWeightGrams, string GoldPurity, string ItemDescription,
        string? ReceiptNumber, decimal ValuationAmount, PaymentFrequency InterestPaymentFrequency,
        DateOnly RenewalOrMaturityDate, string? Notes);

    public sealed record CreateLoanRequest(
        Guid? FamilyMemberId, LoanType LoanType, string LenderName, string AccountNumber,
        decimal PrincipalAmount, decimal InterestRatePercent, InterestType InterestType,
        int TenureMonths, decimal? EmiAmount, int EmiDueDay, DateOnly StartDate,
        string? Notes, GoldLoanInput? GoldLoan, bool GenerateSchedule = true);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateLoan([FromBody] CreateLoanRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.LenderName) || req.PrincipalAmount <= 0 || req.TenureMonths <= 0)
            return BadRequestData<object>("Lender, principal amount, and tenure months are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        var emi = req.EmiAmount is > 0
            ? req.EmiAmount.Value
            : _emiCalculator.CalculateEmi(req.PrincipalAmount, req.InterestRatePercent, req.TenureMonths, req.InterestType);

        var loan = new LoanAccount
        {
            FamilyMemberId = req.FamilyMemberId,
            LoanType = req.LoanType,
            LenderName = req.LenderName.Trim(),
            AccountNumber = req.AccountNumber.Trim(),
            AccountNumberLast4 = MaskingHelper.ExtractLast4(req.AccountNumber),
            PrincipalAmount = req.PrincipalAmount,
            InterestRatePercent = req.InterestRatePercent,
            InterestType = req.InterestType,
            TenureMonths = req.TenureMonths,
            EmiAmount = emi,
            EmiDueDay = Math.Clamp(req.EmiDueDay, 1, 28),
            StartDate = req.StartDate,
            EndDate = req.StartDate.AddMonths(req.TenureMonths),
            OutstandingBalance = req.PrincipalAmount,
            Status = LoanStatus.Active,
            Notes = req.Notes?.Trim()
        };

        if (req.LoanType == LoanType.Gold && req.GoldLoan is not null)
        {
            loan.GoldLoanDetail = new GoldLoanDetail
            {
                PledgedGoldWeightGrams = req.GoldLoan.PledgedGoldWeightGrams,
                GoldPurity = req.GoldLoan.GoldPurity.Trim(),
                ItemDescription = req.GoldLoan.ItemDescription.Trim(),
                ReceiptNumber = req.GoldLoan.ReceiptNumber?.Trim(),
                ValuationAmount = req.GoldLoan.ValuationAmount,
                InterestPaymentFrequency = req.GoldLoan.InterestPaymentFrequency,
                RenewalOrMaturityDate = req.GoldLoan.RenewalOrMaturityDate,
                Notes = req.GoldLoan.Notes?.Trim()
            };
        }

        _db.LoanAccounts.Add(loan);

        if (req.GenerateSchedule)
        {
            foreach (var row in _emiCalculator.GenerateSchedule(loan))
            {
                _db.EmiPayments.Add(new EmiPayment
                {
                    LoanAccount = loan,
                    InstallmentNumber = row.InstallmentNumber,
                    DueDate = row.DueDate,
                    EmiAmount = row.EmiAmount,
                    PrincipalComponent = row.PrincipalComponent,
                    InterestComponent = row.InterestComponent,
                    Status = EmiPaymentStatus.Pending
                });
            }
        }

        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { loan.Id, loan.EmiAmount, maskedAccountNumber = MaskingHelper.MaskIdentifier(loan.AccountNumberLast4) }, "Loan account created.");
    }

    [HttpGet("{loanId:guid}/emis")]
    public async Task<ActionResult<ApiResponse<object>>> GetLoanEmis(Guid loanId, CancellationToken ct)
    {
        var emis = await _db.EmiPayments.AsNoTracking()
            .Where(e => e.LoanAccountId == loanId)
            .OrderBy(e => e.InstallmentNumber)
            .Select(e => new { e.Id, e.InstallmentNumber, e.DueDate, e.EmiAmount, e.PrincipalComponent, e.InterestComponent, e.PaidDate, e.PaidAmount, e.PrepaymentAmount, e.Status, e.PaymentReference, e.Notes })
            .ToListAsync(ct);
        return OkData<object>(emis);
    }

    [HttpGet("emis/monthly")]
    public async Task<ActionResult<ApiResponse<object>>> GetMonthlyEmis([FromQuery] int year, [FromQuery] int month, [FromQuery] Guid? familyMemberId, CancellationToken ct)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var query = _db.EmiPayments.AsNoTracking()
            .Include(e => e.LoanAccount)
            .ThenInclude(l => l.FamilyMember)
            .Where(e => e.DueDate >= start && e.DueDate <= end);

        if (familyMemberId.HasValue)
            query = query.Where(e => e.LoanAccount.FamilyMemberId == familyMemberId.Value);

        var emis = await query
            .OrderBy(e => e.DueDate)
            .Select(e => new { e.Id, e.LoanAccountId, memberName = e.LoanAccount.FamilyMember != null ? e.LoanAccount.FamilyMember.Name : null, lenderName = e.LoanAccount.LenderName, loanType = e.LoanAccount.LoanType, e.InstallmentNumber, e.DueDate, e.EmiAmount, e.PrincipalComponent, e.InterestComponent, e.PaidDate, e.PaidAmount, e.PrepaymentAmount, e.Status })
            .ToListAsync(ct);

        return OkData<object>(new
        {
            totalDue = emis.Sum(e => e.EmiAmount),
            totalPaid = emis.Where(e => e.Status == EmiPaymentStatus.Paid).Sum(e => e.PaidAmount ?? e.EmiAmount),
            pendingCount = emis.Count(e => e.Status != EmiPaymentStatus.Paid),
            items = emis
        });
    }

    public sealed record PayEmiRequest(DateOnly PaidDate, decimal PaidAmount, decimal PrepaymentAmount = 0m, string? PaymentReference = null, string? Notes = null);

    [HttpPost("emis/{emiId:guid}/pay")]
    public async Task<ActionResult<ApiResponse<object>>> MarkEmiPaid(Guid emiId, [FromBody] PayEmiRequest req, CancellationToken ct)
    {
        var emi = await _db.EmiPayments.Include(e => e.LoanAccount).FirstOrDefaultAsync(e => e.Id == emiId, ct);
        if (emi is null) return NotFoundData<object>("EMI installment not found.");

        emi.PaidDate = req.PaidDate;
        emi.PaidAmount = req.PaidAmount;
        emi.PrepaymentAmount = req.PrepaymentAmount;
        emi.Status = EmiPaymentStatus.Paid;
        emi.PaymentReference = req.PaymentReference?.Trim();
        emi.Notes = req.Notes?.Trim();

        emi.LoanAccount.OutstandingBalance = Math.Max(0m, emi.LoanAccount.OutstandingBalance - emi.PrincipalComponent - req.PrepaymentAmount);
        if (emi.LoanAccount.OutstandingBalance == 0m)
            emi.LoanAccount.Status = LoanStatus.Closed;

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { emi.Id, emi.Status, emi.LoanAccount.OutstandingBalance }, "EMI marked as paid.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateLoan(Guid id, [FromBody] CreateLoanRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var loan = await _db.LoanAccounts.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (loan is null) return NotFoundData<object>("Loan not found.");
        loan.FamilyMemberId = req.FamilyMemberId;
        loan.LoanType = req.LoanType;
        loan.LenderName = req.LenderName.Trim();
        if (!string.IsNullOrWhiteSpace(req.AccountNumber))
        {
            loan.AccountNumber = req.AccountNumber.Trim();
            loan.AccountNumberLast4 = MaskingHelper.ExtractLast4(req.AccountNumber);
        }
        loan.PrincipalAmount = req.PrincipalAmount;
        loan.InterestRatePercent = req.InterestRatePercent;
        loan.InterestType = req.InterestType;
        loan.TenureMonths = req.TenureMonths;
        loan.EmiAmount = req.EmiAmount is > 0 ? req.EmiAmount.Value : _emiCalculator.CalculateEmi(req.PrincipalAmount, req.InterestRatePercent, req.TenureMonths, req.InterestType);
        loan.EmiDueDay = Math.Clamp(req.EmiDueDay, 1, 28);
        loan.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { loan.Id }, "Loan updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteLoan(Guid id, CancellationToken ct)
    {
        var loan = await _db.LoanAccounts.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (loan is null) return NotFoundData<object>();
        _db.LoanAccounts.Remove(loan);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Loan archived.");
    }
}
