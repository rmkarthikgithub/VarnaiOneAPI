using Microsoft.EntityFrameworkCore;
using VarnaiOne.Domain.Entities.Alerts;
using VarnaiOne.Domain.Entities.Audit;
using VarnaiOne.Domain.Entities.Directory;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Entities.Finance;
using VarnaiOne.Domain.Entities.Home;
using VarnaiOne.Domain.Entities.Insurance;
using VarnaiOne.Domain.Entities.Loans;
using VarnaiOne.Domain.Entities.Memories;
using VarnaiOne.Domain.Entities.Nutri;
using VarnaiOne.Domain.Entities.Property;
using VarnaiOne.Domain.Entities.Vehicles;
using VarnaiOne.Domain.Entities.Wealth;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Application.Common.Interfaces;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string? UserName { get; }
    string? Role { get; }
    string? FamilyId { get; }
    string? AppScope { get; }
    string? IpAddress { get; }
    string? UserAgent { get; }
    string? CorrelationId { get; }
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly TodayUtc { get; }
}

public interface IEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    string? EncryptNullable(string? plainText);
    string? DecryptNullable(string? cipherText);
}

public interface IAuditLogService
{
    Task LogAsync(
        AuditAction action,
        string module,
        string? entityName = null,
        string? entityId = null,
        string? changedFieldsJson = null,
        string? metadataJson = null,
        int? statusCode = null,
        string? httpMethod = null,
        string? requestPath = null,
        CancellationToken cancellationToken = default);
}

public interface IVarnaiOneDbContext
{
    // family
    DbSet<FamilyMember> FamilyMembers { get; }
    DbSet<HealthProfile> HealthProfiles { get; }
    DbSet<BodyMetric> BodyMetrics { get; }
    DbSet<Career> Careers { get; }
    DbSet<EducationRecord> EducationRecords { get; }

    // finance
    DbSet<ExpenseType> ExpenseTypes { get; }
    DbSet<Expense> Expenses { get; }
    DbSet<Purchase> Purchases { get; }
    DbSet<MonthlyBudget> MonthlyBudgets { get; }
    DbSet<MonthlyBudgetItem> MonthlyBudgetItems { get; }
    DbSet<MonthlySubscription> MonthlySubscriptions { get; }
    DbSet<LendTransaction> LendTransactions { get; }
    DbSet<LendRepayment> LendRepayments { get; }

    // loans
    DbSet<LoanAccount> LoanAccounts { get; }
    DbSet<GoldLoanDetail> GoldLoanDetails { get; }
    DbSet<EmiPayment> EmiPayments { get; }
    DbSet<CreditCard> CreditCards { get; }
    DbSet<CreditCardStatement> CreditCardStatements { get; }

    // insurance
    DbSet<InsurancePolicy> InsurancePolicies { get; }

    // wealth
    DbSet<BankAccount> BankAccounts { get; }
    DbSet<Investment> Investments { get; }
    DbSet<ChitFund> ChitFunds { get; }
    DbSet<ChitFundPayment> ChitFundPayments { get; }

    // vehicles
    DbSet<Vehicle> Vehicles { get; }
    DbSet<VehicleMaintenanceLog> VehicleMaintenanceLogs { get; }

    // home
    DbSet<Appliance> Appliances { get; }
    DbSet<ApplianceServiceLog> ApplianceServiceLogs { get; }
    DbSet<ElectricityBill> ElectricityBills { get; }
    DbSet<SolarLog> SolarLogs { get; }

    // property
    DbSet<PropertyAsset> Properties { get; }
    DbSet<PropertyLease> PropertyLeases { get; }
    DbSet<PropertyTransaction> PropertyTransactions { get; }
    DbSet<ConstructionProject> ConstructionProjects { get; }
    DbSet<ConstructionExpense> ConstructionExpenses { get; }

    // nutri
    DbSet<MemberNutritionProfile> MemberNutritionProfiles { get; }
    DbSet<WeeklyMealPlanItem> WeeklyMealPlanItems { get; }
    DbSet<DailyNutritionLog> DailyNutritionLogs { get; }
    DbSet<KitchenInwardGrocery> KitchenInwardGroceries { get; }
    DbSet<DietaryGuideline> DietaryGuidelines { get; }

    // directory
    DbSet<DirectoryContact> DirectoryContacts { get; }

    // memories
    DbSet<FamilyTrip> FamilyTrips { get; }
    DbSet<MemoryItem> MemoryItems { get; }

    // alerts
    DbSet<ImportantDate> ImportantDates { get; }
    DbSet<Reminder> Reminders { get; }
    DbSet<DevicePushToken> DevicePushTokens { get; }

    // audit
    DbSet<ActivityLog> ActivityLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
