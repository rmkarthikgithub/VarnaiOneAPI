using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Infrastructure.Services;

/// <summary>
/// Exports family-scoped data as RFC-4180 CSV (with formula-injection neutralization) or JSON.
/// Sensitive encrypted identifiers are ALWAYS masked in exports.
/// </summary>
public sealed class ExportService : IExportService
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAuditLogService _audit;
    private readonly IDateTimeProvider _dateTime;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExportService(IVarnaiOneDbContext db, IAuditLogService audit, IDateTimeProvider dateTime)
    {
        _db = db;
        _audit = audit;
        _dateTime = dateTime;
    }

    public async Task<ExportResult> ExportModuleAsync(string module, string format, CancellationToken cancellationToken = default)
    {
        var key = module.Trim().ToLowerInvariant();
        var fmt = format.Trim().ToLowerInvariant() == "csv" ? "csv" : "json";

        object payload = key switch
        {
            "family" => await _db.FamilyMembers.AsNoTracking()
                .Select(m => new { m.Id, m.Name, m.DateOfBirth, m.Gender, m.Relationship, m.BloodGroup, m.Phone, m.Email, m.Notes })
                .ToListAsync(cancellationToken),

            "expenses" or "finance" => await _db.Expenses.AsNoTracking()
                .Include(e => e.ExpenseType)
                .OrderByDescending(e => e.ExpenseDate)
                .Select(e => new { e.Id, ExpenseType = e.ExpenseType.Name, e.Amount, e.ExpenseDate, e.FrequencyType, e.PaymentMode, e.Notes })
                .ToListAsync(cancellationToken),

            "purchases" => await _db.Purchases.AsNoTracking()
                .OrderByDescending(p => p.PurchaseDate)
                .Select(p => new { p.Id, p.PurchaseDate, p.ItemName, p.Category, p.PurchaseChannel, p.StoreOrPlatform, p.OrderNumber, p.Amount, p.PaymentMode, p.ReturnWindowDate, p.WarrantyExpiryDate, p.Notes })
                .ToListAsync(cancellationToken),

            "budgets" => await _db.MonthlyBudgets.AsNoTracking()
                .Include(b => b.ExpenseType)
                .OrderByDescending(b => b.Year).ThenByDescending(b => b.Month)
                .Select(b => new { b.Id, b.Year, b.Month, ExpenseType = b.ExpenseType != null ? b.ExpenseType.Name : "Overall Family", b.PlannedAmount, b.AlertThresholdPercent, b.Notes })
                .ToListAsync(cancellationToken),

            "lend" => await _db.LendTransactions.AsNoTracking()
                .OrderByDescending(l => l.TransactionDate)
                .Select(l => new { l.Id, l.PersonName, l.Type, l.PrincipalAmount, l.PaidAmount, Balance = l.PrincipalAmount - l.PaidAmount, l.TransactionDate, l.DueDate, l.Status, l.Notes })
                .ToListAsync(cancellationToken),

            "loans" => (await _db.LoanAccounts.AsNoTracking()
                .OrderBy(l => l.EmiDueDay)
                .Select(l => new { l.Id, l.LoanType, l.LenderName, l.AccountNumberLast4, l.PrincipalAmount, l.InterestRatePercent, l.InterestType, l.TenureMonths, l.EmiAmount, l.EmiDueDay, l.StartDate, l.EndDate, l.OutstandingBalance, l.Status })
                .ToListAsync(cancellationToken))
                .Select(l => new { l.Id, l.LoanType, l.LenderName, AccountNumber = MaskingHelper.MaskIdentifier(l.AccountNumberLast4), l.PrincipalAmount, l.InterestRatePercent, l.InterestType, l.TenureMonths, l.EmiAmount, l.EmiDueDay, l.StartDate, l.EndDate, l.OutstandingBalance, l.Status })
                .ToList(),

            "insurance" => (await _db.InsurancePolicies.AsNoTracking()
                .Include(p => p.InsuredMember)
                .Select(p => new { p.Id, p.PolicyType, p.Provider, p.PolicyNumberLast4, Member = p.InsuredMember.Name, p.NomineeName, p.SumAssured, p.PremiumAmount, p.PaymentFrequency, p.StartDate, p.RenewalDueDate, p.Status })
                .ToListAsync(cancellationToken))
                .Select(p => new { p.Id, p.PolicyType, p.Provider, PolicyNumber = MaskingHelper.MaskIdentifier(p.PolicyNumberLast4), p.Member, p.NomineeName, p.SumAssured, p.PremiumAmount, p.PaymentFrequency, p.StartDate, p.RenewalDueDate, p.Status })
                .ToList(),

            "bank" or "banks" => (await _db.BankAccounts.AsNoTracking()
                .Include(b => b.FamilyMember)
                .Select(b => new { b.Id, Member = b.FamilyMember.Name, b.BankName, b.AccountType, b.AccountNumberLast4, b.Ifsc, b.Branch, b.NomineeName, b.CurrentBalance, b.IsPrimary })
                .ToListAsync(cancellationToken))
                .Select(b => new { b.Id, b.Member, b.BankName, b.AccountType, AccountNumber = MaskingHelper.MaskIdentifier(b.AccountNumberLast4), b.Ifsc, b.Branch, b.NomineeName, b.CurrentBalance, b.IsPrimary })
                .ToList(),

            "investments" or "wealth" => await _db.Investments.AsNoTracking()
                .Include(i => i.FamilyMember)
                .Select(i => new { i.Id, Member = i.FamilyMember.Name, i.AssetType, i.InstitutionOrPlatform, i.InvestedAmount, i.CurrentValue, i.InterestRatePercent, i.StartDate, i.MaturityDate, i.NomineeName, i.Status })
                .ToListAsync(cancellationToken),

            "vehicles" => await _db.Vehicles.AsNoTracking()
                .Select(v => new { v.Id, v.VehicleType, v.Make, v.Model, v.YearOfManufacture, v.RegistrationNumber, v.PurchaseDate, v.PurchasePrice, v.EstimatedResalePrice, v.CurrentOdometerKm, v.InsuranceExpiryDate, v.PucExpiryDate, v.NextServiceDueDate })
                .ToListAsync(cancellationToken),

            "home" => await _db.Appliances.AsNoTracking()
                .Select(a => new { a.Id, a.Name, a.Category, a.Brand, a.ModelNumber, a.RoomLocation, a.PurchaseDate, a.PurchasePrice, a.WarrantyExpiryDate, a.NextElectricalServiceDate })
                .ToListAsync(cancellationToken),

            "electricity" => await _db.ElectricityBills.AsNoTracking()
                .OrderByDescending(e => e.BillingYear).ThenByDescending(e => e.BillingMonth)
                .Select(e => new { e.Id, e.BillingYear, e.BillingMonth, e.ConsumerNumber, e.UnitsConsumed, e.BillAmount, e.ElectricalMaintenanceCost, e.DueDate, e.PaidDate, e.Status })
                .ToListAsync(cancellationToken),

            "solar" => await _db.SolarLogs.AsNoTracking()
                .OrderByDescending(s => s.LogDate)
                .Select(s => new { s.Id, s.LogDate, s.LogType, s.UnitsGeneratedKwh, s.UnitsExportedKwh, s.InverterStatus, s.MaintenanceCost, s.NextServiceDate, s.Notes })
                .ToListAsync(cancellationToken),

            "property" => await _db.Properties.AsNoTracking()
                .Select(p => new { p.Id, p.Name, p.PropertyType, p.Address, p.AreaSqFt, p.PurchaseDate, p.PurchasePrice, p.CurrentEstimatedValue, p.PropertyTaxDueDate, p.AnnualPropertyTax })
                .ToListAsync(cancellationToken),

            "nutri" => await _db.WeeklyMealPlanItems.AsNoTracking()
                .OrderBy(m => m.DayIndex).ThenBy(m => m.MealOrder)
                .Select(m => new { m.Id, m.DayOfWeek, m.MealType, m.TimeWindow, m.MenuTitle, m.PrimaryGrainOrMillet, m.KeeraiOrVegType, m.ProteinSource, m.IsVegetarian, m.IsCollagenRich, m.IsVitaminCRich, m.CollagenVitCTag })
                .ToListAsync(cancellationToken),

            "directory" => await _db.DirectoryContacts.AsNoTracking()
                .Select(c => new { c.Id, c.Name, c.Role, c.CompanyName, c.Phone, c.AlternatePhone, c.Email, c.Location, c.Rating, c.IsPreferred, c.Notes })
                .ToListAsync(cancellationToken),

            "memories" => await _db.FamilyTrips.AsNoTracking()
                .OrderByDescending(t => t.StartDate)
                .Select(t => new { t.Id, t.Title, t.Destination, t.StartDate, t.EndDate, t.BudgetAmount, t.ActualSpentAmount, t.Status, t.ItineraryNotes })
                .ToListAsync(cancellationToken),

            "alerts" => await _db.Reminders.AsNoTracking()
                .OrderBy(r => r.TargetDate)
                .Select(r => new { r.Id, r.Title, r.Category, r.TargetDate, r.RemindBeforeDays, r.IsRecurring, r.RecurrenceInterval, r.IsCompleted })
                .ToListAsync(cancellationToken),

            _ => throw new KeyNotFoundException($"Export module '{module}' is not supported.")
        };

        await _audit.LogAsync(
            AuditAction.Export,
            key,
            metadataJson: JsonSerializer.Serialize(new { format = fmt }),
            cancellationToken: cancellationToken);

        var stamp = _dateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        if (fmt == "json")
        {
            var json = JsonSerializer.Serialize(payload, JsonOpts);
            return new ExportResult(Encoding.UTF8.GetBytes(json), "application/json", $"varnaione_{key}_{stamp}.json");
        }

        var csv = ConvertToCsv(payload);
        return new ExportResult(Encoding.UTF8.GetBytes(csv), "text/csv; charset=utf-8", $"varnaione_{key}_{stamp}.csv");
    }

    private static string ConvertToCsv(object data)
    {
        if (data is not System.Collections.IEnumerable items)
            return string.Empty;

        var list = items.Cast<object>().ToList();
        if (list.Count == 0)
            return string.Empty;

        var props = list[0].GetType().GetProperties();
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", props.Select(p => EscapeCsv(p.Name))));

        foreach (var item in list)
        {
            var values = props.Select(p => EscapeCsv(p.GetValue(item)?.ToString() ?? string.Empty));
            sb.AppendLine(string.Join(",", values));
        }
        return sb.ToString();
    }

    private static string EscapeCsv(string value)
    {
        // Neutralize spreadsheet formula injection (=, +, -, @, \t, \r)
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
