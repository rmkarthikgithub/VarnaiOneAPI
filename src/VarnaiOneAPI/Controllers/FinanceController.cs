using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Finance;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class FinanceController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public FinanceController(IVarnaiOneDbContext db) => _db = db;

    // ─── Expense Types (3-Letter Autocomplete + Manage) ────────────────────────
    [HttpGet("expense-types")]
    public async Task<ActionResult<ApiResponse<object>>> GetExpenseTypes(
        [FromQuery] string? q,
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var query = _db.ExpenseTypes.AsNoTracking().AsQueryable();
        if (!includeInactive) query = query.Where(t => t.IsActive);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var normalized = NormalizeName(q);
            if (normalized.Length < 3 && !includeInactive)
            {
                return OkData<object>(Array.Empty<object>(), "Type at least 3 characters for autocomplete.");
            }
            query = query.Where(t => t.NormalizedName.Contains(normalized));
        }

        var items = await query
            .OrderByDescending(t => t.UsageCount)
            .ThenBy(t => t.Name)
            .Take(includeInactive ? 200 : 25)
            .Select(t => new { t.Id, t.Name, t.Category, t.UsageCount, t.IsActive, t.IconName, t.ColorHex })
            .ToListAsync(ct);

        return OkData<object>(items);
    }

    public sealed record RenameExpenseTypeRequest(string Name, string? Category, bool? IsActive);

    [HttpPut("expense-types/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateExpenseType(Guid id, [FromBody] RenameExpenseTypeRequest req, CancellationToken ct)
    {
        var type = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (type is null) return NotFoundData<object>("Expense type not found.");

        var normalized = NormalizeName(req.Name);
        var dup = await _db.ExpenseTypes.AnyAsync(t => t.Id != id && t.NormalizedName == normalized, ct);
        if (dup) return BadRequestData<object>("Another expense type with that name already exists. Use merge instead.");

        type.Name = req.Name.Trim();
        type.NormalizedName = normalized;
        if (req.Category is not null) type.Category = req.Category.Trim();
        if (req.IsActive.HasValue) type.IsActive = req.IsActive.Value;

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { type.Id, type.Name, type.IsActive }, "Expense type updated.");
    }

    public sealed record MergeExpenseTypeRequest(Guid SourceTypeId, Guid TargetTypeId);

    [HttpPost("expense-types/merge")]
    public async Task<ActionResult<ApiResponse<object>>> MergeExpenseTypes([FromBody] MergeExpenseTypeRequest req, CancellationToken ct)
    {
        if (req.SourceTypeId == req.TargetTypeId)
            return BadRequestData<object>("Source and target expense types must differ.");

        var source = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.Id == req.SourceTypeId, ct);
        var target = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.Id == req.TargetTypeId, ct);
        if (source is null || target is null) return NotFoundData<object>("Expense type not found.");

        var expenses = await _db.Expenses.Where(e => e.ExpenseTypeId == source.Id).ToListAsync(ct);
        foreach (var e in expenses) e.ExpenseTypeId = target.Id;

        var budgets = await _db.MonthlyBudgets.Where(b => b.ExpenseTypeId == source.Id).ToListAsync(ct);
        foreach (var b in budgets)
        {
            var targetBudgetExists = await _db.MonthlyBudgets.AnyAsync(
                tb => tb.Year == b.Year && tb.Month == b.Month && tb.ExpenseTypeId == target.Id, ct);
            if (!targetBudgetExists) b.ExpenseTypeId = target.Id;
            else _db.MonthlyBudgets.Remove(b);
        }

        target.UsageCount += source.UsageCount;
        target.IsActive = true;
        _db.ExpenseTypes.Remove(source);

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { mergedCount = expenses.Count, target.Id, target.Name }, "Expense types merged.");
    }

    // ─── Expenses (Auto-Maintain Type + Weekly/Monthly/Yearly) ─────────────────
    [HttpGet("expenses")]
    public async Task<ActionResult<ApiResponse<object>>> GetExpenses(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? view = "monthly",
        [FromQuery] ExpenseFrequencyType? frequency = null,
        CancellationToken ct = default)
    {
        var query = _db.Expenses.AsNoTracking().Include(e => e.ExpenseType).Include(e => e.Member).AsQueryable();
        if (from.HasValue) query = query.Where(e => e.ExpenseDate >= from.Value);
        if (to.HasValue) query = query.Where(e => e.ExpenseDate <= to.Value);
        if (frequency.HasValue) query = query.Where(e => e.FrequencyType == frequency.Value);

        var items = await query
            .OrderByDescending(e => e.ExpenseDate)
            .ThenByDescending(e => e.CreatedAt)
            .Select(e => new
            {
                e.Id, e.ExpenseTypeId, expenseTypeName = e.ExpenseType.Name,
                e.MemberId, memberName = e.Member != null ? e.Member.Name : null,
                e.Amount, e.ExpenseDate, e.FrequencyType, e.PaymentMode, e.ReferenceId, e.Notes
            })
            .ToListAsync(ct);

        var byType = items
            .GroupBy(i => i.expenseTypeName)
            .Select(g => new { type = g.Key, total = g.Sum(x => x.Amount), count = g.Count() })
            .OrderByDescending(x => x.total)
            .ToList();

        return OkData<object>(new
        {
            view,
            totalAmount = items.Sum(i => i.Amount),
            count = items.Count,
            byType,
            items
        });
    }

    public sealed record CreateExpenseRequest(
        Guid? ExpenseTypeId, string? ExpenseTypeName, Guid? MemberId,
        decimal Amount, DateOnly ExpenseDate, ExpenseFrequencyType FrequencyType,
        string? PaymentMode, string? ReferenceId, string? Notes);

    [HttpPost("expenses")]
    public async Task<ActionResult<ApiResponse<object>>> CreateExpense([FromBody] CreateExpenseRequest req, CancellationToken ct)
    {
        if (req.Amount <= 0) return BadRequestData<object>("Amount must be greater than zero.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");

        ExpenseType? expenseType = null;
        if (req.ExpenseTypeId.HasValue && req.ExpenseTypeId.Value != Guid.Empty)
        {
            expenseType = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.Id == req.ExpenseTypeId.Value, ct);
        }

        if (expenseType is null)
        {
            if (string.IsNullOrWhiteSpace(req.ExpenseTypeName))
                return BadRequestData<object>("Expense type is required.");

            var normalized = NormalizeName(req.ExpenseTypeName);
            expenseType = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.NormalizedName == normalized, ct);
            if (expenseType is null)
            {
                expenseType = new ExpenseType
                {
                    Name = req.ExpenseTypeName.Trim(),
                    NormalizedName = normalized,
                    UsageCount = 0,
                    IsActive = true
                };
                _db.ExpenseTypes.Add(expenseType);
            }
            else if (!expenseType.IsActive)
            {
                expenseType.IsActive = true;
            }
        }

        expenseType.UsageCount += 1;

        var expense = new Expense
        {
            ExpenseType = expenseType,
            MemberId = req.MemberId,
            Amount = req.Amount,
            ExpenseDate = req.ExpenseDate,
            FrequencyType = req.FrequencyType,
            PaymentMode = req.PaymentMode?.Trim(),
            ReferenceId = req.ReferenceId?.Trim(),
            Notes = req.Notes?.Trim()
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);

        return CreatedData<object>(new
        {
            expense.Id,
            expenseTypeId = expenseType.Id,
            expenseTypeName = expenseType.Name,
            expenseType.UsageCount,
            expense.Amount,
            expense.ExpenseDate
        }, "Expense recorded.");
    }

    [HttpPut("expenses/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateExpense(Guid id, [FromBody] CreateExpenseRequest req, CancellationToken ct)
    {
        if (req.Amount <= 0) return BadRequestData<object>("Amount must be greater than zero.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        if (!await ExistsInTenantAsync(_db.ExpenseTypes, req.ExpenseTypeId, ct))
            return BadRequestData<object>("Invalid expense type reference.");
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (expense is null) return NotFoundData<object>("Expense not found.");

        if (!string.IsNullOrWhiteSpace(req.ExpenseTypeName))
        {
            var normalized = NormalizeName(req.ExpenseTypeName);
            var type = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.NormalizedName == normalized, ct);
            if (type is null)
            {
                type = new ExpenseType { Name = req.ExpenseTypeName.Trim(), NormalizedName = normalized, UsageCount = 1, IsActive = true };
                _db.ExpenseTypes.Add(type);
            }
            expense.ExpenseType = type;
        }
        else if (req.ExpenseTypeId.HasValue && req.ExpenseTypeId.Value != Guid.Empty)
        {
            expense.ExpenseTypeId = req.ExpenseTypeId.Value;
        }

        expense.MemberId = req.MemberId;
        expense.Amount = req.Amount;
        expense.ExpenseDate = req.ExpenseDate;
        expense.FrequencyType = req.FrequencyType;
        expense.PaymentMode = req.PaymentMode?.Trim();
        expense.ReferenceId = req.ReferenceId?.Trim();
        expense.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { expense.Id }, "Expense updated.");
    }

    [HttpDelete("expenses/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteExpense(Guid id, CancellationToken ct)
    {
        var item = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Expenses.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Expense removed.");
    }

    // ─── Online & Shop Purchases ───────────────────────────────────────────────
    [HttpGet("purchases")]
    public async Task<ActionResult<ApiResponse<object>>> GetPurchases(
        [FromQuery] int? year, [FromQuery] int? month, [FromQuery] PurchaseChannel? channel, CancellationToken ct)
    {
        var query = _db.Purchases.AsNoTracking().Include(p => p.PurchasedByMember).AsQueryable();
        if (year.HasValue) query = query.Where(p => p.PurchaseDate.Year == year.Value);
        if (month.HasValue) query = query.Where(p => p.PurchaseDate.Month == month.Value);
        if (channel.HasValue) query = query.Where(p => p.PurchaseChannel == channel.Value);

        var items = await query
            .OrderByDescending(p => p.PurchaseDate)
            .Select(p => new
            {
                p.Id, p.PurchaseDate, p.ItemName, p.Category, p.PurchaseChannel, p.StoreOrPlatform,
                p.OrderNumber, p.Amount, p.PaymentMode, p.PurchasedByMemberId,
                memberName = p.PurchasedByMember != null ? p.PurchasedByMember.Name : null,
                p.ReturnWindowDate, p.WarrantyExpiryDate, p.InvoiceUrl, p.LinkedApplianceId, p.Notes
            })
            .ToListAsync(ct);

        var onlineTotal = items.Where(i => i.PurchaseChannel == PurchaseChannel.Online).Sum(i => i.Amount);
        var shopTotal = items.Where(i => i.PurchaseChannel == PurchaseChannel.Shop).Sum(i => i.Amount);
        var topStores = items.GroupBy(i => i.StoreOrPlatform)
            .Select(g => new { store = g.Key, total = g.Sum(x => x.Amount), count = g.Count() })
            .OrderByDescending(x => x.total)
            .Take(8)
            .ToList();

        return OkData<object>(new
        {
            totalAmount = onlineTotal + shopTotal,
            onlineTotal,
            shopTotal,
            count = items.Count,
            topStores,
            items
        });
    }

    public sealed record CreatePurchaseRequest(
        DateOnly PurchaseDate, string ItemName, string Category, PurchaseChannel PurchaseChannel,
        string StoreOrPlatform, string? OrderNumber, decimal Amount, string? PaymentMode,
        Guid? PurchasedByMemberId, DateOnly? ReturnWindowDate, DateOnly? WarrantyExpiryDate,
        string? InvoiceUrl, Guid? LinkedApplianceId, string? Notes);

    [HttpPost("purchases")]
    public async Task<ActionResult<ApiResponse<object>>> CreatePurchase([FromBody] CreatePurchaseRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ItemName) || req.Amount <= 0)
            return BadRequestData<object>("Item name and positive amount are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.PurchasedByMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        if (!await ExistsInTenantAsync(_db.Appliances, req.LinkedApplianceId, ct))
            return BadRequestData<object>("Invalid appliance reference.");

        var item = new Purchase
        {
            PurchaseDate = req.PurchaseDate, ItemName = req.ItemName.Trim(), Category = req.Category.Trim(),
            PurchaseChannel = req.PurchaseChannel, StoreOrPlatform = req.StoreOrPlatform.Trim(),
            OrderNumber = req.OrderNumber?.Trim(), Amount = req.Amount, PaymentMode = req.PaymentMode?.Trim(),
            PurchasedByMemberId = req.PurchasedByMemberId, ReturnWindowDate = req.ReturnWindowDate,
            WarrantyExpiryDate = req.WarrantyExpiryDate, InvoiceUrl = req.InvoiceUrl?.Trim(),
            LinkedApplianceId = req.LinkedApplianceId, Notes = req.Notes?.Trim()
        };
        _db.Purchases.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id, item.ItemName }, "Purchase recorded.");
    }

    [HttpPut("purchases/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdatePurchase(Guid id, [FromBody] CreatePurchaseRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ItemName) || req.Amount <= 0)
            return BadRequestData<object>("Item name and positive amount are required.");
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.PurchasedByMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        if (!await ExistsInTenantAsync(_db.Appliances, req.LinkedApplianceId, ct))
            return BadRequestData<object>("Invalid appliance reference.");
        var item = await _db.Purchases.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (item is null) return NotFoundData<object>("Purchase not found.");

        item.PurchaseDate = req.PurchaseDate;
        item.ItemName = req.ItemName.Trim();
        item.Category = req.Category.Trim();
        item.PurchaseChannel = req.PurchaseChannel;
        item.StoreOrPlatform = req.StoreOrPlatform.Trim();
        item.OrderNumber = req.OrderNumber?.Trim();
        item.Amount = req.Amount;
        item.PaymentMode = req.PaymentMode?.Trim();
        item.PurchasedByMemberId = req.PurchasedByMemberId;
        item.ReturnWindowDate = req.ReturnWindowDate;
        item.WarrantyExpiryDate = req.WarrantyExpiryDate;
        item.InvoiceUrl = req.InvoiceUrl?.Trim();
        item.LinkedApplianceId = req.LinkedApplianceId;
        item.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Purchase updated.");
    }

    [HttpDelete("purchases/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeletePurchase(Guid id, CancellationToken ct)
    {
        var item = await _db.Purchases.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Purchases.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Purchase removed.");
    }

    // ─── Monthly Budget Planning ───────────────────────────────────────────────
    [HttpGet("budgets")]
    public async Task<ActionResult<ApiResponse<object>>> GetBudgets([FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var budgets = await _db.MonthlyBudgets.AsNoTracking()
            .Include(b => b.ExpenseType)
            .Where(b => b.Year == year && b.Month == month)
            .ToListAsync(ct);

        var expenses = await _db.Expenses.AsNoTracking()
            .Where(e => e.ExpenseDate >= monthStart && e.ExpenseDate <= monthEnd)
            .ToListAsync(ct);
        var totalActual = expenses.Sum(e => e.Amount);

        var rows = budgets.Select(b =>
        {
            var actual = b.ExpenseTypeId is null
                ? totalActual
                : expenses.Where(e => e.ExpenseTypeId == b.ExpenseTypeId).Sum(e => e.Amount);
            var pct = b.PlannedAmount > 0 ? Math.Round((actual / b.PlannedAmount) * 100m, 1) : 0m;
            return new
            {
                b.Id, b.Year, b.Month, b.ExpenseTypeId,
                expenseTypeName = b.ExpenseType != null ? b.ExpenseType.Name : "Overall Family Budget",
                b.PlannedAmount, actualAmount = actual, percentUsed = pct,
                b.AlertThresholdPercent,
                status = pct >= 100 ? "exceeded" : pct >= b.AlertThresholdPercent ? "warning" : "ok",
                b.Notes
            };
        }).OrderBy(r => r.ExpenseTypeId != null).ThenByDescending(r => r.percentUsed).ToList();

        return OkData<object>(rows);
    }

    public sealed record SaveBudgetRequest(int Year, int Month, Guid? ExpenseTypeId, decimal PlannedAmount, int AlertThresholdPercent, string? Notes);

    [HttpPost("budgets")]
    public async Task<ActionResult<ApiResponse<object>>> SaveBudget([FromBody] SaveBudgetRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.ExpenseTypes, req.ExpenseTypeId, ct))
            return BadRequestData<object>("Invalid expense type reference.");
        var existing = await _db.MonthlyBudgets
            .FirstOrDefaultAsync(b => b.Year == req.Year && b.Month == req.Month && b.ExpenseTypeId == req.ExpenseTypeId, ct);

        if (existing is null)
        {
            existing = new MonthlyBudget
            {
                Year = req.Year, Month = req.Month, ExpenseTypeId = req.ExpenseTypeId
            };
            _db.MonthlyBudgets.Add(existing);
        }

        existing.PlannedAmount = req.PlannedAmount;
        existing.AlertThresholdPercent = Math.Clamp(req.AlertThresholdPercent, 10, 100);
        existing.Notes = req.Notes?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { existing.Id }, "Budget saved.");
    }

    [HttpPut("budgets/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBudget(Guid id, [FromBody] SaveBudgetRequest req, CancellationToken ct)
    {
        var b = await _db.MonthlyBudgets.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (b is null) return NotFoundData<object>("Budget not found.");
        b.PlannedAmount = req.PlannedAmount;
        b.AlertThresholdPercent = Math.Clamp(req.AlertThresholdPercent, 10, 100);
        b.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { b.Id }, "Budget updated.");
    }

    [HttpDelete("budgets/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBudget(Guid id, CancellationToken ct)
    {
        var b = await _db.MonthlyBudgets.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (b is null) return NotFoundData<object>();
        _db.MonthlyBudgets.Remove(b);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Budget removed.");
    }

    [HttpPost("budgets/copy-previous")]
    public async Task<ActionResult<ApiResponse<object>>> CopyPreviousMonthBudget([FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        var current = new DateOnly(year, month, 1);
        var prev = current.AddMonths(-1);

        var prevBudgets = await _db.MonthlyBudgets.AsNoTracking()
            .Where(b => b.Year == prev.Year && b.Month == prev.Month)
            .ToListAsync(ct);

        if (prevBudgets.Count == 0)
            return BadRequestData<object>("No budgets found in the previous month to copy.");

        var copied = 0;
        foreach (var pb in prevBudgets)
        {
            var exists = await _db.MonthlyBudgets.AnyAsync(
                b => b.Year == year && b.Month == month && b.ExpenseTypeId == pb.ExpenseTypeId, ct);
            if (exists) continue;

            _db.MonthlyBudgets.Add(new MonthlyBudget
            {
                Year = year, Month = month, ExpenseTypeId = pb.ExpenseTypeId,
                PlannedAmount = pb.PlannedAmount, AlertThresholdPercent = pb.AlertThresholdPercent,
                Notes = pb.Notes
            });
            copied++;
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { copied }, $"Copied {copied} budget line(s) from {prev:MMM yyyy}.");
    }

    // ─── Monthly Budget Mandatory & Custom Payment Checklist ───────────────────
    [HttpGet("budgets/items")]
    public async Task<ActionResult<ApiResponse<object>>> GetBudgetItems(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] string? category = null,
        CancellationToken ct = default)
    {
        var query = _db.MonthlyBudgetItems.AsNoTracking()
            .Where(i => i.Year == year && i.Month == month);
        if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(i => i.Category == category);

        var items = await query
            .OrderBy(i => i.IsPaid)
            .ThenBy(i => i.DueDate == null)
            .ThenBy(i => i.DueDate)
            .ThenBy(i => i.Title)
            .Select(i => new
            {
                i.Id, i.Year, i.Month, i.Title, i.Category, i.SourceEntityId,
                i.DueDate, i.DueAmount, i.IsPaid, i.PaidDate, i.AmountPaid,
                remainingAmount = i.IsPaid ? 0m : Math.Max(0m, i.DueAmount - i.AmountPaid),
                i.Notes
            })
            .ToListAsync(ct);

        var allMonth = await _db.MonthlyBudgetItems.AsNoTracking()
            .Where(i => i.Year == year && i.Month == month)
            .ToListAsync(ct);

        return OkData<object>(new
        {
            year,
            month,
            totalDue = allMonth.Sum(x => x.DueAmount),
            totalPaid = allMonth.Sum(x => x.AmountPaid),
            pendingAmount = allMonth.Where(x => !x.IsPaid).Sum(x => Math.Max(0m, x.DueAmount - x.AmountPaid)),
            paidCount = allMonth.Count(x => x.IsPaid),
            pendingCount = allMonth.Count(x => !x.IsPaid),
            loanDue = allMonth.Where(x => x.Category == "LoanEmi").Sum(x => x.DueAmount),
            creditCardDue = allMonth.Where(x => x.Category == "CreditCard").Sum(x => x.DueAmount),
            customDue = allMonth.Where(x => x.Category != "LoanEmi" && x.Category != "CreditCard").Sum(x => x.DueAmount),
            items
        });
    }

    [HttpPost("budgets/items/sync-loans")]
    public async Task<ActionResult<ApiResponse<object>>> SyncLoanEmisToBudget(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct = default)
    {
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var existingSources = await _db.MonthlyBudgetItems
            .Where(i => i.Year == year && i.Month == month && i.Category == "LoanEmi" && i.SourceEntityId != null)
            .Select(i => i.SourceEntityId!.Value)
            .ToListAsync(ct);
        var existingSet = existingSources.ToHashSet();

        var added = 0;
        var emis = await _db.EmiPayments.AsNoTracking()
            .Include(e => e.LoanAccount)
            .Where(e => e.DueDate >= start && e.DueDate <= end)
            .ToListAsync(ct);

        if (emis.Count > 0)
        {
            foreach (var e in emis)
            {
                if (existingSet.Contains(e.Id)) continue;
                var isPaid = e.Status == EmiPaymentStatus.Paid;
                _db.MonthlyBudgetItems.Add(new MonthlyBudgetItem
                {
                    Year = year,
                    Month = month,
                    Title = $"{e.LoanAccount.LenderName} ({e.LoanAccount.LoanType} EMI #{e.InstallmentNumber})",
                    Category = "LoanEmi",
                    SourceEntityId = e.Id,
                    DueDate = e.DueDate,
                    DueAmount = e.EmiAmount,
                    IsPaid = isPaid,
                    PaidDate = isPaid ? e.PaidDate : null,
                    AmountPaid = isPaid ? (e.PaidAmount ?? e.EmiAmount) : 0m,
                    Notes = "Synced from Loans & EMI"
                });
                added++;
            }
        }
        else
        {
            // Fallback: pull active loans directly if schedule rows aren't present for this month.
            var activeLoans = await _db.LoanAccounts.AsNoTracking()
                .Where(l => l.Status == LoanStatus.Active && l.EmiAmount > 0)
                .ToListAsync(ct);

            foreach (var l in activeLoans)
            {
                if (existingSet.Contains(l.Id)) continue;
                var dueDay = Math.Clamp(l.EmiDueDay <= 0 ? 5 : l.EmiDueDay, 1, DateTime.DaysInMonth(year, month));
                _db.MonthlyBudgetItems.Add(new MonthlyBudgetItem
                {
                    Year = year,
                    Month = month,
                    Title = $"{l.LenderName} ({l.LoanType} EMI)",
                    Category = "LoanEmi",
                    SourceEntityId = l.Id,
                    DueDate = new DateOnly(year, month, dueDay),
                    DueAmount = l.EmiAmount,
                    IsPaid = false,
                    AmountPaid = 0m,
                    Notes = "Synced from Active Loans"
                });
                added++;
            }
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { added }, added > 0 ? $"Synced {added} loan EMI payment(s)." : "All loan EMIs for this month are already synced.");
    }

    public sealed record SaveBudgetItemRequest(
        int Year, int Month, string Title, string Category,
        DateOnly? DueDate, decimal DueAmount, bool IsPaid,
        DateOnly? PaidDate, decimal AmountPaid, string? Notes);

    [HttpPost("budgets/items")]
    public async Task<ActionResult<ApiResponse<object>>> CreateBudgetItem([FromBody] SaveBudgetItemRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || req.DueAmount < 0)
            return BadRequestData<object>("Title and valid due amount are required.");

        var item = new MonthlyBudgetItem
        {
            Year = req.Year,
            Month = req.Month,
            Title = req.Title.Trim(),
            Category = string.IsNullOrWhiteSpace(req.Category) ? "Custom" : req.Category.Trim(),
            DueDate = req.DueDate,
            DueAmount = req.DueAmount,
            IsPaid = req.IsPaid,
            PaidDate = req.IsPaid ? (req.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow)) : null,
            AmountPaid = req.IsPaid ? (req.AmountPaid > 0 ? req.AmountPaid : req.DueAmount) : req.AmountPaid,
            Notes = req.Notes?.Trim()
        };
        _db.MonthlyBudgetItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id }, "Monthly payment item added.");
    }

    [HttpPut("budgets/items/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateBudgetItem(Guid id, [FromBody] SaveBudgetItemRequest req, CancellationToken ct)
    {
        var item = await _db.MonthlyBudgetItems.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null) return NotFoundData<object>("Payment item not found.");

        item.Title = req.Title.Trim();
        item.Category = string.IsNullOrWhiteSpace(req.Category) ? "Custom" : req.Category.Trim();
        item.DueDate = req.DueDate;
        item.DueAmount = req.DueAmount;
        item.IsPaid = req.IsPaid;
        item.PaidDate = req.IsPaid ? (req.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow)) : null;
        item.AmountPaid = req.IsPaid ? (req.AmountPaid > 0 ? req.AmountPaid : req.DueAmount) : req.AmountPaid;
        item.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Monthly payment item updated.");
    }

    public sealed record MarkBudgetItemPaidRequest(bool IsPaid, DateOnly? PaidDate, decimal? AmountPaid, string? Notes);

    [HttpPost("budgets/items/{id:guid}/pay")]
    public async Task<ActionResult<ApiResponse<object>>> MarkBudgetItemPaid(Guid id, [FromBody] MarkBudgetItemPaidRequest req, CancellationToken ct)
    {
        var item = await _db.MonthlyBudgetItems.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null) return NotFoundData<object>("Payment item not found.");

        item.IsPaid = req.IsPaid;
        if (req.IsPaid)
        {
            item.PaidDate = req.PaidDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
            item.AmountPaid = req.AmountPaid is > 0 ? req.AmountPaid.Value : item.DueAmount;
        }
        else
        {
            item.PaidDate = null;
            item.AmountPaid = 0m;
        }
        if (req.Notes is not null) item.Notes = req.Notes.Trim();

        // If this item is linked to a loans.EmiPayment, sync paid state back cleanly.
        if (req.IsPaid && item.Category == "LoanEmi" && item.SourceEntityId.HasValue)
        {
            var emi = await _db.EmiPayments.Include(e => e.LoanAccount)
                .FirstOrDefaultAsync(e => e.Id == item.SourceEntityId.Value, ct);
            if (emi is not null && emi.Status != EmiPaymentStatus.Paid)
            {
                emi.Status = EmiPaymentStatus.Paid;
                emi.PaidDate = item.PaidDate;
                emi.PaidAmount = item.AmountPaid;
                emi.LoanAccount.OutstandingBalance = Math.Max(0m, emi.LoanAccount.OutstandingBalance - emi.PrincipalComponent);
                if (emi.LoanAccount.OutstandingBalance == 0m)
                    emi.LoanAccount.Status = LoanStatus.Closed;
            }
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id, item.IsPaid, item.PaidDate, item.AmountPaid }, req.IsPaid ? "Marked as paid." : "Marked as pending.");
    }

    [HttpPost("budgets/items/copy-previous")]
    public async Task<ActionResult<ApiResponse<object>>> CopyPreviousBudgetItems(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct = default)
    {
        var current = new DateOnly(year, month, 1);
        var prev = current.AddMonths(-1);

        var prevItems = await _db.MonthlyBudgetItems.AsNoTracking()
            .Where(i => i.Year == prev.Year && i.Month == prev.Month && i.Category != "LoanEmi")
            .ToListAsync(ct);
        if (prevItems.Count == 0)
            return BadRequestData<object>("No non-loan payment items found in the previous month to copy.");

        var existingTitles = (await _db.MonthlyBudgetItems.AsNoTracking()
            .Where(i => i.Year == year && i.Month == month)
            .Select(i => i.Title.ToLower())
            .ToListAsync(ct)).ToHashSet();

        var copied = 0;
        foreach (var p in prevItems)
        {
            if (existingTitles.Contains(p.Title.ToLower())) continue;
            DateOnly? nextDue = null;
            if (p.DueDate.HasValue)
            {
                var day = Math.Min(p.DueDate.Value.Day, DateTime.DaysInMonth(year, month));
                nextDue = new DateOnly(year, month, day);
            }
            _db.MonthlyBudgetItems.Add(new MonthlyBudgetItem
            {
                Year = year, Month = month, Title = p.Title, Category = p.Category,
                DueDate = nextDue, DueAmount = p.DueAmount, IsPaid = false,
                AmountPaid = 0m, Notes = p.Notes
            });
            copied++;
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { copied }, $"Copied {copied} recurring payment(s) from {prev:MMM yyyy}.");
    }

    [HttpDelete("budgets/items/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBudgetItem(Guid id, CancellationToken ct)
    {
        var item = await _db.MonthlyBudgetItems.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.MonthlyBudgetItems.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Payment item removed.");
    }

    // ─── Lending & Borrowing (Refactored from VarnaiOne Prototype) ─────────────
    [HttpGet("lend")]
    public async Task<ActionResult<ApiResponse<object>>> GetLendTransactions(CancellationToken ct)
    {
        var items = await _db.LendTransactions.AsNoTracking()
            .Include(l => l.Repayments.OrderByDescending(r => r.PaymentDate))
            .OrderByDescending(l => l.TransactionDate)
            .Select(l => new
            {
                l.Id,
                l.PersonName,
                l.PersonPhone,
                l.Type,
                l.PrincipalAmount,
                paidAmount = l.Repayments.Sum(r => r.Amount),
                balance = l.PrincipalAmount - l.Repayments.Sum(r => r.Amount),
                l.TransactionDate,
                l.DueDate,
                l.InterestRatePercent,
                status = l.Repayments.Sum(r => r.Amount) >= l.PrincipalAmount
                    ? LendStatus.Settled
                    : (l.Repayments.Sum(r => r.Amount) > 0 ? LendStatus.Partial : LendStatus.Open),
                l.Notes,
                repayments = l.Repayments.Select(r => new { r.Id, r.PaymentDate, r.Amount, r.PaymentMode, r.Notes })
            })
            .ToListAsync(ct);

        return OkData<object>(new
        {
            totalLentOutstanding = items.Where(i => i.Type == LendTransactionType.Lent && i.status != LendStatus.Settled).Sum(i => Math.Max(0m, i.balance)),
            totalBorrowedOutstanding = items.Where(i => i.Type == LendTransactionType.Borrowed && i.status != LendStatus.Settled).Sum(i => Math.Max(0m, i.balance)),
            items
        });
    }

    public sealed record CreateLendRequest(
        string PersonName, string? PersonPhone, LendTransactionType Type, decimal PrincipalAmount,
        DateOnly TransactionDate, DateOnly? DueDate, decimal? InterestRatePercent, string? Notes);

    [HttpPost("lend")]
    public async Task<ActionResult<ApiResponse<object>>> CreateLend([FromBody] CreateLendRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.PersonName) || req.PrincipalAmount <= 0)
            return BadRequestData<object>("Person name and positive amount are required.");

        var item = new LendTransaction
        {
            PersonName = req.PersonName.Trim(), PersonPhone = req.PersonPhone?.Trim(),
            Type = req.Type, PrincipalAmount = req.PrincipalAmount,
            TransactionDate = req.TransactionDate, DueDate = req.DueDate,
            InterestRatePercent = req.InterestRatePercent, PaidAmount = 0m,
            Status = LendStatus.Open, Notes = req.Notes?.Trim()
        };
        _db.LendTransactions.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id }, "Lend/Borrow record added.");
    }

    public sealed record AddRepaymentRequest(DateOnly PaymentDate, decimal Amount, string? PaymentMode, string? Notes);

    [HttpPost("lend/{id:guid}/repayments")]
    public async Task<ActionResult<ApiResponse<object>>> AddRepayment(Guid id, [FromBody] AddRepaymentRequest req, CancellationToken ct)
    {
        if (req.Amount <= 0) return BadRequestData<object>("Repayment amount must be positive.");

        var txn = await _db.LendTransactions
            .Include(l => l.Repayments)
            .FirstOrDefaultAsync(l => l.Id == id, ct);
        if (txn is null) return NotFoundData<object>("Transaction not found.");

        // Calculate existing sum BEFORE calling Add(), because EF Core relationship fix-up
        // immediately appends the newly added entity to txn.Repayments.
        var existingPaid = txn.Repayments.Sum(r => r.Amount);
        var remaining = Math.Max(0m, txn.PrincipalAmount - existingPaid);
        if (req.Amount > remaining)
            return BadRequestData<object>($"Repayment amount (₹{req.Amount:N2}) exceeds remaining balance (₹{remaining:N2}).");

        var rep = new LendRepayment
        {
            LendTransactionId = txn.Id,
            PaymentDate = req.PaymentDate,
            Amount = req.Amount,
            PaymentMode = string.IsNullOrWhiteSpace(req.PaymentMode) ? "UPI" : req.PaymentMode.Trim(),
            Notes = req.Notes?.Trim()
        };
        _db.LendRepayments.Add(rep);

        txn.PaidAmount = existingPaid + req.Amount;
        txn.Status = txn.PaidAmount >= txn.PrincipalAmount
            ? LendStatus.Settled
            : (txn.PaidAmount > 0 ? LendStatus.Partial : LendStatus.Open);

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { txn.Id, repaymentId = rep.Id, txn.PaidAmount, balance = txn.PrincipalAmount - txn.PaidAmount, txn.Status }, "Repayment recorded.");
    }

    [HttpPut("lend/{id:guid}/repayments/{repaymentId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateRepayment(Guid id, Guid repaymentId, [FromBody] AddRepaymentRequest req, CancellationToken ct)
    {
        if (req.Amount <= 0) return BadRequestData<object>("Repayment amount must be positive.");

        var txn = await _db.LendTransactions
            .Include(l => l.Repayments)
            .FirstOrDefaultAsync(l => l.Id == id, ct);
        if (txn is null) return NotFoundData<object>("Transaction not found.");

        var rep = txn.Repayments.FirstOrDefault(r => r.Id == repaymentId);
        if (rep is null) return NotFoundData<object>("Repayment entry not found.");

        var otherPaid = txn.Repayments.Where(r => r.Id != repaymentId).Sum(r => r.Amount);
        var maxAllowed = Math.Max(0m, txn.PrincipalAmount - otherPaid);
        if (req.Amount > maxAllowed)
            return BadRequestData<object>($"Repayment amount (₹{req.Amount:N2}) exceeds allowed balance (₹{maxAllowed:N2}).");

        rep.PaymentDate = req.PaymentDate;
        rep.Amount = req.Amount;
        rep.PaymentMode = string.IsNullOrWhiteSpace(req.PaymentMode) ? "UPI" : req.PaymentMode.Trim();
        rep.Notes = req.Notes?.Trim();

        txn.PaidAmount = otherPaid + req.Amount;
        txn.Status = txn.PaidAmount >= txn.PrincipalAmount
            ? LendStatus.Settled
            : (txn.PaidAmount > 0 ? LendStatus.Partial : LendStatus.Open);

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { txn.Id, repaymentId = rep.Id, txn.PaidAmount, balance = txn.PrincipalAmount - txn.PaidAmount, txn.Status }, "Repayment updated.");
    }

    [HttpDelete("lend/{id:guid}/repayments/{repaymentId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteRepayment(Guid id, Guid repaymentId, CancellationToken ct)
    {
        var txn = await _db.LendTransactions
            .Include(l => l.Repayments)
            .FirstOrDefaultAsync(l => l.Id == id, ct);
        if (txn is null) return NotFoundData<object>("Transaction not found.");

        var rep = txn.Repayments.FirstOrDefault(r => r.Id == repaymentId);
        if (rep is null) return NotFoundData<object>("Repayment entry not found.");

        _db.LendRepayments.Remove(rep);
        txn.PaidAmount = txn.Repayments.Where(r => r.Id != repaymentId).Sum(r => r.Amount);
        txn.Status = txn.PaidAmount >= txn.PrincipalAmount
            ? LendStatus.Settled
            : (txn.PaidAmount > 0 ? LendStatus.Partial : LendStatus.Open);

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { txn.Id, txn.PaidAmount, balance = txn.PrincipalAmount - txn.PaidAmount, txn.Status }, "Repayment removed.");
    }

    [HttpPut("lend/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateLend(Guid id, [FromBody] CreateLendRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.PersonName) || req.PrincipalAmount <= 0)
            return BadRequestData<object>("Person name and positive amount are required.");
        var item = await _db.LendTransactions.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (item is null) return NotFoundData<object>("Transaction not found.");
        item.PersonName = req.PersonName.Trim();
        item.PersonPhone = req.PersonPhone?.Trim();
        item.Type = req.Type;
        item.PrincipalAmount = req.PrincipalAmount;
        item.TransactionDate = req.TransactionDate;
        item.DueDate = req.DueDate;
        item.InterestRatePercent = req.InterestRatePercent;
        item.Notes = req.Notes?.Trim();
        item.Status = item.PaidAmount >= item.PrincipalAmount ? LendStatus.Settled : item.PaidAmount > 0 ? LendStatus.Partial : LendStatus.Open;
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Lend/Borrow record updated.");
    }

    [HttpDelete("lend/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteLend(Guid id, CancellationToken ct)
    {
        var txn = await _db.LendTransactions.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (txn is null) return NotFoundData<object>();
        _db.LendTransactions.Remove(txn);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Transaction removed.");
    }

    // ─── Monthly Subscriptions (Online, Mobile Recharge, Internet, AI Plans, Other) ─
    [HttpGet("subscriptions")]
    public async Task<ActionResult<ApiResponse<object>>> GetSubscriptions(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        [FromQuery] string? category = null,
        CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var y = year ?? today.Year;
        var m = Math.Clamp(month ?? today.Month, 1, 12);
        var monthTag = $"{y:D4}-{m:D2}";

        var allSubs = await _db.MonthlySubscriptions.AsNoTracking()
            .OrderByDescending(s => s.IsActive)
            .ThenBy(s => s.BillingDay)
            .ThenBy(s => s.Name)
            .ToListAsync(ct);

        var monthRefPrefix = "SUB:";
        var monthRefSuffix = $":{monthTag}";
        var postedExpenses = await _db.Expenses.AsNoTracking()
            .Where(e => e.ReferenceId != null
                        && e.ReferenceId.StartsWith(monthRefPrefix)
                        && e.ReferenceId.EndsWith(monthRefSuffix))
            .Select(e => new { e.Id, e.ReferenceId, e.ExpenseDate, e.Amount })
            .ToListAsync(ct);

        var postedMap = postedExpenses
            .GroupBy(e => e.ReferenceId!)
            .ToDictionary(g => g.Key, g => g.First());

        var enriched = allSubs.Select(s =>
        {
            var refKey = $"SUB:{s.Id}:{monthTag}";
            var hasPosted = postedMap.TryGetValue(refKey, out var exp);
            return new
            {
                s.Id,
                s.Name,
                s.Category,
                s.Provider,
                s.Amount,
                s.BillingDay,
                s.PaymentMode,
                s.IsAutoPay,
                s.IsActive,
                s.Notes,
                isPostedThisMonth = hasPosted,
                postedExpenseId = hasPosted ? (Guid?)exp!.Id : null,
                postedDate = hasPosted ? (DateOnly?)exp!.ExpenseDate : null,
                postedAmount = hasPosted ? (decimal?)exp!.Amount : null
            };
        }).ToList();

        var filtered = (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            ? enriched.Where(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList()
            : enriched;

        var activeAll = enriched.Where(x => x.IsActive).ToList();

        return OkData<object>(new
        {
            year = y,
            month = m,
            totalMonthlyActive = activeAll.Sum(x => x.Amount),
            activeCount = activeAll.Count,
            postedCount = activeAll.Count(x => x.isPostedThisMonth),
            pendingCount = activeAll.Count(x => !x.isPostedThisMonth),
            postedAmount = activeAll.Where(x => x.isPostedThisMonth).Sum(x => x.postedAmount ?? x.Amount),
            pendingAmount = activeAll.Where(x => !x.isPostedThisMonth).Sum(x => x.Amount),
            autoPayCount = activeAll.Count(x => x.IsAutoPay),
            byCategory = activeAll
                .GroupBy(x => x.Category)
                .Select(g => new { category = g.Key, total = g.Sum(x => x.Amount), count = g.Count() })
                .OrderByDescending(x => x.total)
                .ToList(),
            items = filtered
        });
    }

    public sealed record SaveSubscriptionRequest(
        string Name, string Category, string? Provider, decimal Amount,
        int BillingDay, string? PaymentMode, bool IsAutoPay, bool IsActive,
        string? Notes, bool PostToCurrentMonth = false, int? Year = null, int? Month = null);

    [HttpPost("subscriptions")]
    public async Task<ActionResult<ApiResponse<object>>> CreateSubscription([FromBody] SaveSubscriptionRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || req.Amount <= 0)
            return BadRequestData<object>("Subscription name and positive amount are required.");

        var sub = new MonthlySubscription
        {
            Name = req.Name.Trim(),
            Category = string.IsNullOrWhiteSpace(req.Category) ? "Online" : req.Category.Trim(),
            Provider = req.Provider?.Trim(),
            Amount = req.Amount,
            BillingDay = Math.Clamp(req.BillingDay, 1, 28),
            PaymentMode = string.IsNullOrWhiteSpace(req.PaymentMode) ? "UPI" : req.PaymentMode.Trim(),
            IsAutoPay = req.IsAutoPay,
            IsActive = req.IsActive,
            Notes = req.Notes?.Trim()
        };
        _db.MonthlySubscriptions.Add(sub);
        await _db.SaveChangesAsync(ct);

        Guid? postedExpenseId = null;
        if (req.PostToCurrentMonth && sub.IsActive)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var y = req.Year ?? today.Year;
            var m = Math.Clamp(req.Month ?? today.Month, 1, 12);
            postedExpenseId = await PostSingleSubscriptionExpenseAsync(sub, y, m, ct);
        }

        return CreatedData<object>(new { sub.Id, postedExpenseId }, postedExpenseId.HasValue
            ? "Subscription saved and added to monthly expenses."
            : "Subscription saved.");
    }

    [HttpPut("subscriptions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSubscription(Guid id, [FromBody] SaveSubscriptionRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || req.Amount <= 0)
            return BadRequestData<object>("Subscription name and positive amount are required.");

        var sub = await _db.MonthlySubscriptions.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (sub is null) return NotFoundData<object>("Subscription not found.");

        sub.Name = req.Name.Trim();
        sub.Category = string.IsNullOrWhiteSpace(req.Category) ? "Online" : req.Category.Trim();
        sub.Provider = req.Provider?.Trim();
        sub.Amount = req.Amount;
        sub.BillingDay = Math.Clamp(req.BillingDay, 1, 28);
        sub.PaymentMode = string.IsNullOrWhiteSpace(req.PaymentMode) ? "UPI" : req.PaymentMode.Trim();
        sub.IsAutoPay = req.IsAutoPay;
        sub.IsActive = req.IsActive;
        sub.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { sub.Id }, "Subscription updated.");
    }

    [HttpDelete("subscriptions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSubscription(Guid id, CancellationToken ct)
    {
        var sub = await _db.MonthlySubscriptions.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (sub is null) return NotFoundData<object>();
        _db.MonthlySubscriptions.Remove(sub);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Subscription removed.");
    }

    [HttpPost("subscriptions/{id:guid}/post-expense")]
    public async Task<ActionResult<ApiResponse<object>>> PostSubscriptionToExpense(
        Guid id,
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        CancellationToken ct = default)
    {
        var sub = await _db.MonthlySubscriptions.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (sub is null) return NotFoundData<object>("Subscription not found.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var y = year ?? today.Year;
        var m = Math.Clamp(month ?? today.Month, 1, 12);
        var expenseId = await PostSingleSubscriptionExpenseAsync(sub, y, m, ct);
        if (!expenseId.HasValue)
            return OkData<object>(new { posted = false }, "Already posted to this month's expenses.");

        return OkData<object>(new { posted = true, expenseId }, $"Added '{sub.Name}' to {new DateOnly(y, m, 1):MMM yyyy} expenses.");
    }

    [HttpPost("subscriptions/sync-expenses")]
    public async Task<ActionResult<ApiResponse<object>>> SyncAllSubscriptionsToExpenses(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var y = year ?? today.Year;
        var m = Math.Clamp(month ?? today.Month, 1, 12);

        var activeSubs = await _db.MonthlySubscriptions
            .Where(s => s.IsActive)
            .ToListAsync(ct);

        var added = 0;
        var totalAdded = 0m;
        foreach (var sub in activeSubs)
        {
            var expenseId = await PostSingleSubscriptionExpenseAsync(sub, y, m, ct);
            if (expenseId.HasValue)
            {
                added++;
                totalAdded += sub.Amount;
            }
        }

        return OkData<object>(
            new { added, totalAmount = totalAdded, year = y, month = m },
            added > 0
                ? $"Synced {added} subscription(s) totaling ₹{totalAdded:N2} into monthly expenses."
                : "All active subscriptions are already added to this month's expenses.");
    }

    private async Task<Guid?> PostSingleSubscriptionExpenseAsync(MonthlySubscription sub, int year, int month, CancellationToken ct)
    {
        var monthTag = $"{year:D4}-{month:D2}";
        var refKey = $"SUB:{sub.Id}:{monthTag}";
        var alreadyPosted = await _db.Expenses.AnyAsync(e => e.ReferenceId == refKey, ct);
        if (alreadyPosted) return null;

        var typeName = sub.Name.Trim();
        var normalized = NormalizeName(typeName);
        var expenseType = await _db.ExpenseTypes.FirstOrDefaultAsync(t => t.NormalizedName == normalized, ct);
        if (expenseType is null)
        {
            expenseType = new ExpenseType
            {
                Name = typeName,
                NormalizedName = normalized,
                Category = sub.Category,
                UsageCount = 0,
                IsActive = true
            };
            _db.ExpenseTypes.Add(expenseType);
        }
        else if (!expenseType.IsActive)
        {
            expenseType.IsActive = true;
        }
        expenseType.UsageCount += 1;

        var day = Math.Clamp(sub.BillingDay, 1, DateTime.DaysInMonth(year, month));
        var expense = new Expense
        {
            ExpenseType = expenseType,
            Amount = sub.Amount,
            ExpenseDate = new DateOnly(year, month, day),
            FrequencyType = ExpenseFrequencyType.Monthly,
            PaymentMode = string.IsNullOrWhiteSpace(sub.PaymentMode) ? "UPI" : sub.PaymentMode,
            ReferenceId = refKey,
            Notes = string.IsNullOrWhiteSpace(sub.Provider)
                ? $"Monthly subscription ({sub.Category})" + (string.IsNullOrWhiteSpace(sub.Notes) ? "" : $" · {sub.Notes}")
                : $"{sub.Provider} ({sub.Category})" + (string.IsNullOrWhiteSpace(sub.Notes) ? "" : $" · {sub.Notes}")
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);
        return expense.Id;
    }

    private static string NormalizeName(string input) =>
        string.Join(' ', input.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
