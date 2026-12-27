using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class DashboardController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IDateTimeProvider _dateTime;
    private readonly IAlertAggregatorService _alertAggregator;

    public DashboardController(
        IVarnaiOneDbContext db,
        IDateTimeProvider dateTime,
        IAlertAggregatorService alertAggregator)
    {
        _db = db;
        _dateTime = dateTime;
        _alertAggregator = alertAggregator;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<object>>> GetSummary(CancellationToken ct)
    {
        var today = _dateTime.TodayUtc;
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var bankTotal = await _db.BankAccounts.AsNoTracking().SumAsync(b => (decimal?)b.CurrentBalance, ct) ?? 0m;
        var investmentTotal = await _db.Investments.AsNoTracking().Where(i => i.Status == InvestmentStatus.Active).SumAsync(i => (decimal?)i.CurrentValue, ct) ?? 0m;
        var propertyTotal = await _db.Properties.AsNoTracking().SumAsync(p => p.CurrentEstimatedValue ?? p.PurchasePrice ?? 0m, ct);
        var vehicleResaleTotal = await _db.Vehicles.AsNoTracking().SumAsync(v => v.EstimatedResalePrice ?? 0m, ct);
        var loanLiability = await _db.LoanAccounts.AsNoTracking().Where(l => l.Status == LoanStatus.Active).SumAsync(l => (decimal?)l.OutstandingBalance, ct) ?? 0m;
        var creditCardOutstanding = await _db.CreditCards.AsNoTracking().Where(c => c.Status == CreditCardStatus.Active).SumAsync(c => (decimal?)c.TotalOutstanding, ct) ?? 0m;
        var creditCardMonthlyEmi = await _db.CreditCards.AsNoTracking().Where(c => c.Status == CreditCardStatus.Active).SumAsync(c => (decimal?)c.MonthlyEmiAmount, ct) ?? 0m;
        var creditCardMinDue = await _db.CreditCards.AsNoTracking().Where(c => c.Status == CreditCardStatus.Active).SumAsync(c => (decimal?)c.MinimumAmountDue, ct) ?? 0m;

        var monthExpenseTotal = await _db.Expenses.AsNoTracking()
            .Where(e => e.ExpenseDate >= monthStart && e.ExpenseDate <= monthEnd)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

        var monthPurchaseTotal = await _db.Purchases.AsNoTracking()
            .Where(p => p.PurchaseDate >= monthStart && p.PurchaseDate <= monthEnd)
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var monthlyBudget = await _db.MonthlyBudgets.AsNoTracking()
            .Where(b => b.Year == today.Year && b.Month == today.Month && b.ExpenseTypeId == null)
            .Select(b => (decimal?)b.PlannedAmount)
            .FirstOrDefaultAsync(ct) ?? 0m;

        var monthlyEmiCommitment = (await _db.LoanAccounts.AsNoTracking()
            .Where(l => l.Status == LoanStatus.Active)
            .SumAsync(l => (decimal?)l.EmiAmount, ct) ?? 0m) + creditCardMonthlyEmi;

        var netLentOut = await _db.LendTransactions.AsNoTracking()
            .Where(l => l.Type == LendTransactionType.Lent && l.Status != LendStatus.Settled)
            .SumAsync(l => (decimal?)(l.PrincipalAmount - l.PaidAmount), ct) ?? 0m;

        var netBorrowed = await _db.LendTransactions.AsNoTracking()
            .Where(l => l.Type == LendTransactionType.Borrowed && l.Status != LendStatus.Settled)
            .SumAsync(l => (decimal?)(l.PrincipalAmount - l.PaidAmount), ct) ?? 0m;

        var familyMemberCount = await _db.FamilyMembers.AsNoTracking().CountAsync(ct);
        var activePolicyCount = await _db.InsurancePolicies.AsNoTracking().CountAsync(p => p.Status == PolicyStatus.Active, ct);
        var vehicleCount = await _db.Vehicles.AsNoTracking().CountAsync(ct);

        // 6-month cashflow trend for charts
        var sixMonthsAgo = monthStart.AddMonths(-5);
        var expSeriesRaw = await _db.Expenses.AsNoTracking()
            .Where(e => e.ExpenseDate >= sixMonthsAgo && e.ExpenseDate <= monthEnd)
            .Select(e => new { e.ExpenseDate.Year, e.ExpenseDate.Month, e.Amount })
            .ToListAsync(ct);
        var purSeriesRaw = await _db.Purchases.AsNoTracking()
            .Where(p => p.PurchaseDate >= sixMonthsAgo && p.PurchaseDate <= monthEnd)
            .Select(p => new { p.PurchaseDate.Year, p.PurchaseDate.Month, p.Amount })
            .ToListAsync(ct);

        var cashflowSeries = Enumerable.Range(0, 6).Select(i =>
        {
            var dt = sixMonthsAgo.AddMonths(i);
            var exp = expSeriesRaw.Where(x => x.Year == dt.Year && x.Month == dt.Month).Sum(x => x.Amount);
            var pur = purSeriesRaw.Where(x => x.Year == dt.Year && x.Month == dt.Month).Sum(x => x.Amount);
            return new { month = dt.ToString("MMM yy"), year = dt.Year, monthNum = dt.Month, expenses = exp, purchases = pur, total = exp + pur };
        }).ToList();

        var assetAllocation = await _db.Investments.AsNoTracking()
            .Where(i => i.Status == InvestmentStatus.Active)
            .GroupBy(i => i.AssetType)
            .Select(g => new { label = g.Key.ToString(), value = g.Sum(x => x.CurrentValue) })
            .ToListAsync(ct);

        var upcomingAlerts = await _alertAggregator.GetUpcomingAlertsAsync(30, ct);

        var totalAssets = bankTotal + investmentTotal + propertyTotal + vehicleResaleTotal + netLentOut;
        var totalLiabilities = loanLiability + creditCardOutstanding + netBorrowed;

        return OkData<object>(new
        {
            netWorth = totalAssets - totalLiabilities,
            totalAssets,
            totalLiabilities,
            bankBalance = bankTotal,
            investmentValue = investmentTotal,
            propertyValue = propertyTotal,
            vehicleValue = vehicleResaleTotal,
            outstandingLoans = loanLiability,
            creditCardOutstanding,
            creditCardMonthlyEmi,
            creditCardMinDue,
            netLentOut,
            netBorrowed,
            monthlyExpenses = monthExpenseTotal,
            monthlyPurchases = monthPurchaseTotal,
            monthlyTotalSpend = monthExpenseTotal + monthPurchaseTotal,
            monthlyBudget,
            budgetUsedPercent = monthlyBudget > 0 ? Math.Round(((monthExpenseTotal + monthPurchaseTotal) / monthlyBudget) * 100m, 1) : 0m,
            monthlyEmiCommitment,
            familyMemberCount,
            activePolicyCount,
            vehicleCount,
            criticalAlertsCount = upcomingAlerts.Count(a => a.Severity == "critical"),
            upcomingAlertsCount = upcomingAlerts.Count,
            upcomingAlerts = upcomingAlerts.Take(8),
            cashflowSeries,
            assetAllocation
        });
    }
}
