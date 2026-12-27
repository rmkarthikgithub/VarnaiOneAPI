using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Infrastructure.Services;

public sealed class AlertAggregatorService : IAlertAggregatorService
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IDateTimeProvider _dateTime;

    public AlertAggregatorService(IVarnaiOneDbContext db, IDateTimeProvider dateTime)
    {
        _db = db;
        _dateTime = dateTime;
    }

    public async Task<IReadOnlyList<AggregatedAlertItem>> GetUpcomingAlertsAsync(
        int lookaheadDays = 30,
        CancellationToken cancellationToken = default)
    {
        var today = _dateTime.TodayUtc;
        var cutoff = today.AddDays(Math.Clamp(lookaheadDays, 1, 365));
        var alerts = new List<AggregatedAlertItem>();

        void AddIfDue(string id, string module, string category, string title, string subtitle, DateOnly dueDate, decimal? amount = null, Guid? entityId = null)
        {
            var days = dueDate.DayNumber - today.DayNumber;
            if (days > lookaheadDays) return;
            var severity = days < 0 || days <= 3 ? "critical" : days <= 10 ? "warning" : "info";
            alerts.Add(new AggregatedAlertItem(id, module, category, title, subtitle, dueDate, days, severity, amount, entityId));
        }

        // 1. EMIs
        var emis = await _db.EmiPayments.AsNoTracking()
            .Include(e => e.LoanAccount)
            .Where(e => e.Status != EmiPaymentStatus.Paid && e.Status != EmiPaymentStatus.Skipped && e.DueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var e in emis)
            AddIfDue($"emi:{e.Id}", "loans", "EMI Due", $"{e.LoanAccount.LenderName} EMI #{e.InstallmentNumber}", $"Loan {e.LoanAccount.LoanType}", e.DueDate, e.EmiAmount, e.LoanAccountId);

        // 2. Gold Loan Renewals
        var goldLoans = await _db.GoldLoanDetails.AsNoTracking()
            .Include(g => g.LoanAccount)
            .Where(g => g.LoanAccount.Status == LoanStatus.Active && g.RenewalOrMaturityDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var g in goldLoans)
            AddIfDue($"gold:{g.Id}", "loans", "Gold Loan Renewal", $"{g.LoanAccount.LenderName} Gold Renewal", $"{g.PledgedGoldWeightGrams:0.##}g {g.GoldPurity}", g.RenewalOrMaturityDate, g.ValuationAmount, g.LoanAccountId);

        // 2b. Credit Card Payment Due Dates
        var creditCards = await _db.CreditCards.AsNoTracking()
            .Include(c => c.FamilyMember)
            .Where(c => c.Status == CreditCardStatus.Active && c.TotalOutstanding > 0 && c.CurrentDueDate != null && c.CurrentDueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var c in creditCards)
        {
            var holder = c.FamilyMember is null ? string.Empty : $" · {c.FamilyMember.Name}";
            var sub = $"Min due ₹{c.MinimumAmountDue:N0} · EMI ₹{c.MonthlyEmiAmount:N0}{holder}";
            AddIfDue($"cc:{c.Id}", "loans", "Credit Card Bill Due", $"{c.BankName} {c.CardName} (•••• {c.CardLast4})", sub, c.CurrentDueDate!.Value, c.TotalOutstanding, c.Id);
        }

        // 3. Insurance Renewals
        var policies = await _db.InsurancePolicies.AsNoTracking()
            .Include(p => p.InsuredMember)
            .Where(p => p.Status == PolicyStatus.Active && p.RenewalDueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var p in policies)
            AddIfDue($"ins:{p.Id}", "insurance", "Insurance Renewal", $"{p.Provider} ({p.PolicyType})", $"Member: {p.InsuredMember.Name}", p.RenewalDueDate, p.PremiumAmount, p.Id);

        // 4. Investment Maturities
        var investments = await _db.Investments.AsNoTracking()
            .Where(i => i.Status == InvestmentStatus.Active && i.MaturityDate != null && i.MaturityDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var i in investments)
            AddIfDue($"inv:{i.Id}", "wealth", "Investment Maturity", $"{i.InstitutionOrPlatform} ({i.AssetType})", "Maturity approaching", i.MaturityDate!.Value, i.CurrentValue, i.Id);

        // 4b. Local Chit Fund Monthly Due Dates
        var chitPayments = await _db.ChitFundPayments.AsNoTracking()
            .Include(p => p.ChitFund)
            .Where(p => p.ChitFund.Status == ChitFundStatus.Active && !p.IsPaid && p.DueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var p in chitPayments)
        {
            var tag = p.IsAgentMonth ? "Agent Month" : $"Month #{p.MonthNumber}/{p.ChitFund.TotalMonths}";
            AddIfDue($"chit:{p.Id}", "chit-funds", "Chit Fund Due", $"{p.ChitFund.ChitName} ({tag})", $"Share saved: ₹{p.ShareAmount:N0}", p.DueDate, p.PayableAmount, p.ChitFundId);
        }

        // 5. Vehicle Insurance / PUC / Service
        var vehicles = await _db.Vehicles.AsNoTracking().ToListAsync(cancellationToken);
        foreach (var v in vehicles)
        {
            var label = $"{v.Make} {v.Model}";
            if (v.InsuranceExpiryDate is not null)
                AddIfDue($"veh-ins:{v.Id}", "vehicles", "Vehicle Insurance", $"{label} Insurance", v.RegistrationNumber ?? v.VehicleType.ToString(), v.InsuranceExpiryDate.Value, null, v.Id);
            if (v.PucExpiryDate is not null)
                AddIfDue($"veh-puc:{v.Id}", "vehicles", "Vehicle PUC", $"{label} PUC Expiry", v.RegistrationNumber ?? v.VehicleType.ToString(), v.PucExpiryDate.Value, null, v.Id);
            if (v.NextServiceDueDate is not null)
                AddIfDue($"veh-svc:{v.Id}", "vehicles", "Vehicle Service", $"{label} Service Due", v.RegistrationNumber ?? v.VehicleType.ToString(), v.NextServiceDueDate.Value, null, v.Id);
        }

        // 6. Home Appliance Warranty & Service
        var appliances = await _db.Appliances.AsNoTracking().ToListAsync(cancellationToken);
        foreach (var a in appliances)
        {
            if (a.WarrantyExpiryDate is not null && a.WarrantyExpiryDate >= today.AddDays(-7))
                AddIfDue($"app-war:{a.Id}", "home", "Warranty Expiry", $"{a.Name} Warranty", a.Brand ?? a.Category.ToString(), a.WarrantyExpiryDate.Value, null, a.Id);
            if (a.NextElectricalServiceDate is not null)
                AddIfDue($"app-svc:{a.Id}", "home", "Appliance Service", $"{a.Name} Service", a.RoomLocation ?? "Home", a.NextElectricalServiceDate.Value, null, a.Id);
        }

        // 7. Purchase Return & Warranty Windows
        var purchases = await _db.Purchases.AsNoTracking()
            .Where(p => (p.ReturnWindowDate != null && p.ReturnWindowDate >= today.AddDays(-2) && p.ReturnWindowDate <= cutoff)
                     || (p.WarrantyExpiryDate != null && p.WarrantyExpiryDate >= today.AddDays(-7) && p.WarrantyExpiryDate <= cutoff))
            .ToListAsync(cancellationToken);
        foreach (var p in purchases)
        {
            if (p.ReturnWindowDate is not null && p.ReturnWindowDate >= today.AddDays(-2))
                AddIfDue($"pur-ret:{p.Id}", "finance", "Return Window", $"Return window: {p.ItemName}", p.StoreOrPlatform, p.ReturnWindowDate.Value, p.Amount, p.Id);
            if (p.WarrantyExpiryDate is not null && p.WarrantyExpiryDate >= today.AddDays(-7))
                AddIfDue($"pur-war:{p.Id}", "finance", "Purchase Warranty", $"Warranty: {p.ItemName}", p.StoreOrPlatform, p.WarrantyExpiryDate.Value, p.Amount, p.Id);
        }

        // 8. Solar Service
        var solarServices = await _db.SolarLogs.AsNoTracking()
            .Where(s => s.NextServiceDate != null && s.NextServiceDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var s in solarServices)
            AddIfDue($"sol:{s.Id}", "home", "Solar Service", $"Solar {s.LogType} Due", s.InverterStatus ?? "Rooftop Solar", s.NextServiceDate!.Value, null, s.Id);

        // 9. Property Tax & Lease End
        var properties = await _db.Properties.AsNoTracking()
            .Where(p => p.PropertyTaxDueDate != null && p.PropertyTaxDueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var p in properties)
            AddIfDue($"prop-tax:{p.Id}", "property", "Property Tax", $"{p.Name} Tax Due", p.PropertyType.ToString(), p.PropertyTaxDueDate!.Value, p.AnnualPropertyTax, p.Id);

        var leases = await _db.PropertyLeases.AsNoTracking()
            .Include(l => l.Property)
            .Where(l => l.Status == LeaseStatus.Active && l.LeaseEndDate != null && l.LeaseEndDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var l in leases)
            AddIfDue($"lease:{l.Id}", "property", "Lease Expiry", $"Lease ending: {l.Property.Name}", $"Tenant: {l.TenantName}", l.LeaseEndDate!.Value, l.MonthlyRent, l.PropertyId);

        // 10. Lending Due Dates
        var lends = await _db.LendTransactions.AsNoTracking()
            .Where(l => l.Status != LendStatus.Settled && l.DueDate != null && l.DueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var l in lends)
            AddIfDue($"lend:{l.Id}", "finance", l.Type == LendTransactionType.Lent ? "Collect Money" : "Repay Borrowed", $"{l.PersonName} ({l.Type})", "Pending balance", l.DueDate!.Value, l.PrincipalAmount - l.PaidAmount, l.Id);

        // 11. Education Term Fees
        var edu = await _db.EducationRecords.AsNoTracking()
            .Include(e => e.Member)
            .Where(e => e.TermFeeDueDate != null && e.TermFeeDueDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var e in edu)
            AddIfDue($"edu:{e.Id}", "family", "Term Fee Due", $"{e.Member.Name} - {e.InstitutionName}", e.GradeOrProgram, e.TermFeeDueDate!.Value, e.TermFeeAmount, e.Id);

        // 12. Monthly Budget Thresholds (80% / 100%)
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var budgets = await _db.MonthlyBudgets.AsNoTracking()
            .Include(b => b.ExpenseType)
            .Where(b => b.Year == today.Year && b.Month == today.Month)
            .ToListAsync(cancellationToken);
        if (budgets.Count > 0)
        {
            var monthExpenses = await _db.Expenses.AsNoTracking()
                .Where(e => e.ExpenseDate >= monthStart && e.ExpenseDate <= monthEnd)
                .ToListAsync(cancellationToken);
            var totalActual = monthExpenses.Sum(e => e.Amount);
            foreach (var b in budgets)
            {
                if (b.PlannedAmount <= 0) continue;
                var actual = b.ExpenseTypeId is null
                    ? totalActual
                    : monthExpenses.Where(e => e.ExpenseTypeId == b.ExpenseTypeId).Sum(e => e.Amount);
                var pct = (actual / b.PlannedAmount) * 100m;
                if (pct >= b.AlertThresholdPercent)
                {
                    var label = b.ExpenseType?.Name ?? "Overall Monthly Budget";
                    var sev = pct >= 100m ? "critical" : "warning";
                    alerts.Add(new AggregatedAlertItem(
                        $"bgt:{b.Id}", "finance", "Budget Alert",
                        $"{label}: {pct:0.#}% used",
                        $"Spent {actual:N0} of {b.PlannedAmount:N0}",
                        monthEnd, monthEnd.DayNumber - today.DayNumber, sev, actual, b.Id));
                }
            }
        }

        // 13. Important Dates
        var importantDates = await _db.ImportantDates.AsNoTracking().ToListAsync(cancellationToken);
        foreach (var d in importantDates)
        {
            var nextDate = d.IsRecurringYearly
                ? NextYearlyOccurrence(d.EventDate, today)
                : d.EventDate;
            if (nextDate <= cutoff && nextDate >= today.AddDays(-1))
                AddIfDue($"date:{d.Id}", "alerts", d.EventType.ToString(), d.Title, d.Notes ?? "Important family date", nextDate, null, d.Id);
        }

        // 14. Custom Reminders (including auto-scheduled monthly weight & height checkups)
        var reminders = await _db.Reminders.AsNoTracking()
            .Where(r => !r.IsCompleted && r.TargetDate <= cutoff)
            .ToListAsync(cancellationToken);
        foreach (var r in reminders)
            AddIfDue($"rem:{r.Id}", r.SourceModule ?? "alerts", r.Category, r.Title, r.Description ?? "Reminder", r.TargetDate, null, r.Id);

        return alerts
            .OrderBy(a => a.DaysRemaining)
            .ThenByDescending(a => a.Severity == "critical")
            .ToList();
    }

    private static DateOnly NextYearlyOccurrence(DateOnly original, DateOnly today)
    {
        var day = Math.Min(original.Day, DateTime.DaysInMonth(today.Year, original.Month));
        var thisYear = new DateOnly(today.Year, original.Month, day);
        if (thisYear >= today.AddDays(-1)) return thisYear;

        var nextYear = today.Year + 1;
        day = Math.Min(original.Day, DateTime.DaysInMonth(nextYear, original.Month));
        return new DateOnly(nextYear, original.Month, day);
    }
}
