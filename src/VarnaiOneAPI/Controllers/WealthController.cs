using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Wealth;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class WealthController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAuditLogService _audit;

    public WealthController(IVarnaiOneDbContext db, IAuditLogService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet("bank-accounts")]
    public async Task<ActionResult<ApiResponse<object>>> GetBankAccounts(CancellationToken ct)
    {
        var accounts = await _db.BankAccounts.AsNoTracking().Include(b => b.FamilyMember).OrderByDescending(b => b.IsPrimary).ToListAsync(ct);
        return OkData<object>(new
        {
            totalBalance = accounts.Sum(a => a.CurrentBalance),
            items = accounts.Select(a => new
            {
                a.Id, a.FamilyMemberId, memberName = a.FamilyMember.Name,
                a.BankName, a.AccountType,
                maskedAccountNumber = MaskingHelper.MaskIdentifier(a.AccountNumberLast4),
                a.Ifsc, a.Branch, a.NomineeName, a.CurrentBalance, a.IsPrimary
            })
        });
    }

    [HttpPost("bank-accounts/{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealBankAccount(Guid id, CancellationToken ct)
    {
        var account = await _db.BankAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct);
        if (account is null) return NotFoundData<object>();

        await _audit.LogAsync(AuditAction.Reveal, "wealth", nameof(BankAccount), id.ToString(), cancellationToken: ct);
        return OkData<object>(new { account.Id, account.AccountNumber, account.CustomerId, account.Notes });
    }

    public sealed record CreateBankAccountRequest(
        Guid FamilyMemberId, string BankName, BankAccountType AccountType, string AccountNumber,
        string Ifsc, string? Branch, string? CustomerId, string? NomineeName, decimal CurrentBalance,
        bool IsPrimary, string? Notes);

    [HttpPost("bank-accounts")]
    public async Task<ActionResult<ApiResponse<object>>> CreateBankAccount([FromBody] CreateBankAccountRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var account = new BankAccount
        {
            FamilyMemberId = req.FamilyMemberId, BankName = req.BankName.Trim(),
            AccountType = req.AccountType, AccountNumber = req.AccountNumber.Trim(),
            AccountNumberLast4 = MaskingHelper.ExtractLast4(req.AccountNumber),
            Ifsc = req.Ifsc.Trim().ToUpperInvariant(), Branch = req.Branch?.Trim(),
            CustomerId = req.CustomerId?.Trim(), NomineeName = req.NomineeName?.Trim(),
            CurrentBalance = req.CurrentBalance, IsPrimary = req.IsPrimary, Notes = req.Notes?.Trim()
        };
        _db.BankAccounts.Add(account);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { account.Id, maskedAccountNumber = MaskingHelper.MaskIdentifier(account.AccountNumberLast4) }, "Bank account added.");
    }

    [HttpPut("bank-accounts/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBankAccount(Guid id, [FromBody] CreateBankAccountRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var account = await _db.BankAccounts.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (account is null) return NotFoundData<object>("Bank account not found.");
        account.FamilyMemberId = req.FamilyMemberId;
        account.BankName = req.BankName.Trim();
        account.AccountType = req.AccountType;
        if (!string.IsNullOrWhiteSpace(req.AccountNumber))
        {
            account.AccountNumber = req.AccountNumber.Trim();
            account.AccountNumberLast4 = MaskingHelper.ExtractLast4(req.AccountNumber);
        }
        account.Ifsc = req.Ifsc.Trim().ToUpperInvariant();
        account.Branch = req.Branch?.Trim();
        if (req.CustomerId is not null) account.CustomerId = req.CustomerId.Trim();
        account.NomineeName = req.NomineeName?.Trim();
        account.CurrentBalance = req.CurrentBalance;
        account.IsPrimary = req.IsPrimary;
        account.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { account.Id }, "Bank account updated.");
    }

    [HttpDelete("bank-accounts/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBankAccount(Guid id, CancellationToken ct)
    {
        var item = await _db.BankAccounts.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.BankAccounts.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Bank account archived.");
    }

    [HttpGet("investments")]
    public async Task<ActionResult<ApiResponse<object>>> GetInvestments(CancellationToken ct)
    {
        var items = await _db.Investments.AsNoTracking().Include(i => i.FamilyMember)
            .OrderByDescending(i => i.CurrentValue)
            .Select(i => new
            {
                i.Id, i.FamilyMemberId, memberName = i.FamilyMember.Name,
                i.AssetType, i.InstitutionOrPlatform, i.InvestedAmount, i.CurrentValue,
                gainLoss = i.CurrentValue - i.InvestedAmount,
                i.InterestRatePercent, i.StartDate, i.MaturityDate, i.NomineeName, i.Status
            })
            .ToListAsync(ct);

        return OkData<object>(new
        {
            totalInvested = items.Where(i => i.Status == InvestmentStatus.Active).Sum(i => i.InvestedAmount),
            totalCurrentValue = items.Where(i => i.Status == InvestmentStatus.Active).Sum(i => i.CurrentValue),
            allocation = items.Where(i => i.Status == InvestmentStatus.Active)
                .GroupBy(i => i.AssetType)
                .Select(g => new { type = g.Key.ToString(), value = g.Sum(x => x.CurrentValue) }),
            items
        });
    }

    public sealed record CreateInvestmentRequest(
        Guid FamilyMemberId, InvestmentAssetType AssetType, string InstitutionOrPlatform,
        string? FolioOrAccountRef, decimal InvestedAmount, decimal CurrentValue,
        decimal? InterestRatePercent, DateOnly StartDate, DateOnly? MaturityDate,
        string? NomineeName, string? Notes);

    [HttpPost("investments")]
    public async Task<ActionResult<ApiResponse<object>>> CreateInvestment([FromBody] CreateInvestmentRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var inv = new Investment
        {
            FamilyMemberId = req.FamilyMemberId, AssetType = req.AssetType,
            InstitutionOrPlatform = req.InstitutionOrPlatform.Trim(),
            FolioOrAccountRef = req.FolioOrAccountRef?.Trim(),
            InvestedAmount = req.InvestedAmount, CurrentValue = req.CurrentValue,
            InterestRatePercent = req.InterestRatePercent, StartDate = req.StartDate,
            MaturityDate = req.MaturityDate, NomineeName = req.NomineeName?.Trim(),
            Status = InvestmentStatus.Active, Notes = req.Notes?.Trim()
        };
        _db.Investments.Add(inv);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { inv.Id }, "Investment added.");
    }

    [HttpPut("investments/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateInvestment(Guid id, [FromBody] CreateInvestmentRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.FamilyMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var inv = await _db.Investments.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (inv is null) return NotFoundData<object>("Investment not found.");
        inv.FamilyMemberId = req.FamilyMemberId;
        inv.AssetType = req.AssetType;
        inv.InstitutionOrPlatform = req.InstitutionOrPlatform.Trim();
        if (req.FolioOrAccountRef is not null) inv.FolioOrAccountRef = req.FolioOrAccountRef.Trim();
        inv.InvestedAmount = req.InvestedAmount;
        inv.CurrentValue = req.CurrentValue;
        inv.InterestRatePercent = req.InterestRatePercent;
        inv.StartDate = req.StartDate;
        inv.MaturityDate = req.MaturityDate;
        inv.NomineeName = req.NomineeName?.Trim();
        inv.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { inv.Id }, "Investment updated.");
    }

    [HttpPost("investments/{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealInvestment(Guid id, CancellationToken ct)
    {
        var inv = await _db.Investments.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, ct);
        if (inv is null) return NotFoundData<object>("Investment not found.");
        await _audit.LogAsync(AuditAction.Reveal, "wealth", nameof(Investment), id.ToString(), cancellationToken: ct);
        return OkData<object>(new { inv.Id, inv.FolioOrAccountRef, inv.Notes });
    }

    [HttpDelete("investments/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteInvestment(Guid id, CancellationToken ct)
    {
        var item = await _db.Investments.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Investments.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Investment archived.");
    }
}
