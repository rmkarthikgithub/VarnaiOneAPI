using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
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
using VarnaiOne.Infrastructure.Security;

namespace VarnaiOne.Infrastructure.Persistence;

public sealed class VarnaiOneDbContext : DbContext, IVarnaiOneDbContext
{
    public const string UnauthenticatedTenantSentinel = "__UNAUTHENTICATED__";

    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IEncryptionService _encryptionService;

    /// <summary>
    /// Evaluated per EF Core query execution so tenant isolation is parameterized dynamically.
    /// Fails closed to a sentinel value when no FamilyId claim is present in the JWT.
    /// </summary>
    public string CurrentFamilyId =>
        string.IsNullOrWhiteSpace(_currentUserService.FamilyId)
            ? UnauthenticatedTenantSentinel
            : _currentUserService.FamilyId!;

    public VarnaiOneDbContext(
        DbContextOptions<VarnaiOneDbContext> options,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        IEncryptionService encryptionService)
        : base(options)
    {
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _encryptionService = encryptionService;
    }

    // family
    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();
    public DbSet<HealthProfile> HealthProfiles => Set<HealthProfile>();
    public DbSet<BodyMetric> BodyMetrics => Set<BodyMetric>();
    public DbSet<Career> Careers => Set<Career>();
    public DbSet<EducationRecord> EducationRecords => Set<EducationRecord>();

    // finance
    public DbSet<ExpenseType> ExpenseTypes => Set<ExpenseType>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<MonthlyBudget> MonthlyBudgets => Set<MonthlyBudget>();
    public DbSet<MonthlyBudgetItem> MonthlyBudgetItems => Set<MonthlyBudgetItem>();
    public DbSet<MonthlySubscription> MonthlySubscriptions => Set<MonthlySubscription>();
    public DbSet<LendTransaction> LendTransactions => Set<LendTransaction>();
    public DbSet<LendRepayment> LendRepayments => Set<LendRepayment>();

    // loans
    public DbSet<LoanAccount> LoanAccounts => Set<LoanAccount>();
    public DbSet<GoldLoanDetail> GoldLoanDetails => Set<GoldLoanDetail>();
    public DbSet<EmiPayment> EmiPayments => Set<EmiPayment>();
    public DbSet<CreditCard> CreditCards => Set<CreditCard>();
    public DbSet<CreditCardStatement> CreditCardStatements => Set<CreditCardStatement>();

    // insurance
    public DbSet<InsurancePolicy> InsurancePolicies => Set<InsurancePolicy>();

    // wealth
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<ChitFund> ChitFunds => Set<ChitFund>();
    public DbSet<ChitFundPayment> ChitFundPayments => Set<ChitFundPayment>();

    // vehicles
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleMaintenanceLog> VehicleMaintenanceLogs => Set<VehicleMaintenanceLog>();

    // home
    public DbSet<Appliance> Appliances => Set<Appliance>();
    public DbSet<ApplianceServiceLog> ApplianceServiceLogs => Set<ApplianceServiceLog>();
    public DbSet<ElectricityBill> ElectricityBills => Set<ElectricityBill>();
    public DbSet<SolarLog> SolarLogs => Set<SolarLog>();

    // property
    public DbSet<PropertyAsset> Properties => Set<PropertyAsset>();
    public DbSet<PropertyLease> PropertyLeases => Set<PropertyLease>();
    public DbSet<PropertyTransaction> PropertyTransactions => Set<PropertyTransaction>();
    public DbSet<ConstructionProject> ConstructionProjects => Set<ConstructionProject>();
    public DbSet<ConstructionExpense> ConstructionExpenses => Set<ConstructionExpense>();

    // nutri
    public DbSet<MemberNutritionProfile> MemberNutritionProfiles => Set<MemberNutritionProfile>();
    public DbSet<WeeklyMealPlanItem> WeeklyMealPlanItems => Set<WeeklyMealPlanItem>();
    public DbSet<DailyNutritionLog> DailyNutritionLogs => Set<DailyNutritionLog>();
    public DbSet<KitchenInwardGrocery> KitchenInwardGroceries => Set<KitchenInwardGrocery>();
    public DbSet<DietaryGuideline> DietaryGuidelines => Set<DietaryGuideline>();

    // directory
    public DbSet<DirectoryContact> DirectoryContacts => Set<DirectoryContact>();

    // memories
    public DbSet<FamilyTrip> FamilyTrips => Set<FamilyTrip>();
    public DbSet<MemoryItem> MemoryItems => Set<MemoryItem>();

    // alerts
    public DbSet<ImportantDate> ImportantDates => Set<ImportantDate>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<DevicePushToken> DevicePushTokens => Set<DevicePushToken>();

    // audit
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VarnaiOneDbContext).Assembly);

        var encryptedConverter = new EncryptedStringConverter(_encryptionService);
        var nullableEncryptedConverter = new NullableEncryptedStringConverter(_encryptionService);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            // 1. Default all FK delete behaviors to Restrict to prevent accidental cascades and SQL multiple cascade path errors.
            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // 2. Apply base column conventions for every BaseEntity table.
            if (typeof(BaseEntity).IsAssignableFrom(clrType))
            {
                var entityBuilder = modelBuilder.Entity(clrType);
                entityBuilder.HasKey(nameof(BaseEntity.Id));
                entityBuilder.Property(nameof(BaseEntity.FamilyId)).HasMaxLength(64).IsRequired();
                entityBuilder.Property(nameof(BaseEntity.CreatedBy)).HasMaxLength(128).IsRequired();
                entityBuilder.Property(nameof(BaseEntity.UpdatedBy)).HasMaxLength(128);
                entityBuilder.Property(nameof(BaseEntity.DeletedBy)).HasMaxLength(128);
                entityBuilder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
                entityBuilder.Property(nameof(BaseEntity.IsDeleted)).HasDefaultValue(false).IsRequired();
                entityBuilder.Property(nameof(BaseEntity.RowVersion)).IsRowVersion();

                // Index FamilyId + IsDeleted for fast tenant-scoped queries across all 13 schemas.
                entityBuilder.HasIndex(nameof(BaseEntity.FamilyId), nameof(BaseEntity.IsDeleted));

                // Global Query Filter: !e.IsDeleted && e.FamilyId == this.CurrentFamilyId
                ApplyTenantAndSoftDeleteFilter(modelBuilder, clrType);
            }

            // 3. Apply AES-256-GCM value converter to every property marked with [EncryptedColumn].
            foreach (var property in entityType.GetProperties())
            {
                var propInfo = property.PropertyInfo;
                if (propInfo is null || !Attribute.IsDefined(propInfo, typeof(EncryptedColumnAttribute)))
                    continue;

                if (property.ClrType == typeof(string))
                {
                    if (property.IsNullable)
                    {
                        property.SetValueConverter(nullableEncryptedConverter);
                    }
                    else
                    {
                        property.SetValueConverter(encryptedConverter);
                    }

                    // Ensure column can hold Base64-encoded AES-256-GCM nonce + tag + ciphertext.
                    var existingMax = property.GetMaxLength();
                    if (existingMax is null || existingMax < 512)
                    {
                        property.SetMaxLength(Math.Max(existingMax ?? 0, 1024));
                    }
                }
            }
        }
    }

    private void ApplyTenantAndSoftDeleteFilter(ModelBuilder modelBuilder, Type entityClrType)
    {
        var parameter = Expression.Parameter(entityClrType, "e");

        var isDeletedProp = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
        var notDeleted = Expression.Not(isDeletedProp);

        var familyIdProp = Expression.Property(parameter, nameof(IFamilyScoped.FamilyId));
        var currentFamilyIdProp = Expression.Property(Expression.Constant(this), nameof(CurrentFamilyId));
        var sameFamily = Expression.Equal(familyIdProp, currentFamilyIdProp);

        var combined = Expression.AndAlso(notDeleted, sameFamily);
        var lambda = Expression.Lambda(combined, parameter);

        modelBuilder.Entity(entityClrType).HasQueryFilter(lambda);
    }

    public override int SaveChanges()
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditAndSoftDeleteRules()
    {
        var now = _dateTimeProvider.UtcNow;
        var userId = _currentUserService.UserId ?? "system";
        var familyId = _currentUserService.FamilyId;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            // Enforce append-only immutability on audit.ActivityLogs.
            if (entry.Entity is ActivityLog &&
                entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException(
                    "audit.ActivityLogs is immutable. Modifying or deleting audit entries is strictly prohibited.");
            }

            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = entry.Entity.CreatedAt == default ? now : entry.Entity.CreatedAt;
                    if (string.IsNullOrWhiteSpace(entry.Entity.CreatedBy))
                        entry.Entity.CreatedBy = userId;

                    if (string.IsNullOrWhiteSpace(entry.Entity.FamilyId))
                    {
                        if (string.IsNullOrWhiteSpace(familyId))
                        {
                            throw new UnauthorizedAccessException(
                                $"Cannot insert {entry.Entity.GetType().Name} without a valid FamilyId claim.");
                        }
                        entry.Entity.FamilyId = familyId;
                    }
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    // Prevent cross-tenant FamilyId mutation after creation.
                    entry.Property(e => e.FamilyId).IsModified = false;
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedBy).IsModified = false;

                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userId;
                    break;

                case EntityState.Deleted:
                    // Convert physical delete into non-destructive soft delete.
                    entry.State = EntityState.Modified;
                    entry.Property(e => e.FamilyId).IsModified = false;
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedBy).IsModified = false;

                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = now;
                    entry.Entity.DeletedBy = userId;
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = userId;
                    break;
            }
        }
    }
}
