using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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

namespace VarnaiOne.Infrastructure.Persistence.Configurations;

// =========================================================================
// Schema 1: family
// =========================================================================
public sealed class FamilyMemberConfig : IEntityTypeConfiguration<FamilyMember>
{
    public void Configure(EntityTypeBuilder<FamilyMember> b)
    {
        b.ToTable("Members", "family");
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.Gender).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Relationship).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.BloodGroup).HasMaxLength(10);
        b.Property(x => x.Phone).HasMaxLength(25);
        b.Property(x => x.Email).HasMaxLength(200);
        b.Property(x => x.AvatarUrl).HasMaxLength(500);
        b.Property(x => x.Notes).HasMaxLength(2000);
    }
}

public sealed class HealthProfileConfig : IEntityTypeConfiguration<HealthProfile>
{
    public void Configure(EntityTypeBuilder<HealthProfile> b)
    {
        b.ToTable("HealthProfiles", "family");
        b.Property(x => x.Allergies).HasMaxLength(1000);
        b.Property(x => x.ChronicConditions).HasMaxLength(1000);
        b.Property(x => x.Medications).HasMaxLength(1500);
        b.Property(x => x.PrimaryDoctorName).HasMaxLength(150);
        b.Property(x => x.PrimaryDoctorPhone).HasMaxLength(25);
        b.Property(x => x.DoctorNotes).HasMaxLength(2048); // Encrypted
        b.Property(x => x.EmergencyNotes).HasMaxLength(1000);
        b.HasOne(x => x.Member).WithOne(m => m.HealthProfile).HasForeignKey<HealthProfile>(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.MemberId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public sealed class BodyMetricConfig : IEntityTypeConfiguration<BodyMetric>
{
    public void Configure(EntityTypeBuilder<BodyMetric> b)
    {
        b.ToTable("BodyMetrics", "family");
        b.Property(x => x.WeightKg).HasPrecision(6, 2);
        b.Property(x => x.HeightCm).HasPrecision(6, 2);
        b.Property(x => x.Bmi).HasPrecision(5, 2);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.Member).WithMany(m => m.BodyMetrics).HasForeignKey(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.MemberId, x.RecordedDate });
    }
}

public sealed class CareerConfig : IEntityTypeConfiguration<Career>
{
    public void Configure(EntityTypeBuilder<Career> b)
    {
        b.ToTable("Careers", "family");
        b.Property(x => x.Occupation).HasMaxLength(150).IsRequired();
        b.Property(x => x.CompanyOrBusinessName).HasMaxLength(200);
        b.Property(x => x.Role).HasMaxLength(150);
        b.Property(x => x.Location).HasMaxLength(150);
        b.Property(x => x.CompensationNotes).HasMaxLength(1024); // Encrypted
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.Member).WithMany(m => m.Careers).HasForeignKey(x => x.MemberId);
    }
}

public sealed class EducationRecordConfig : IEntityTypeConfiguration<EducationRecord>
{
    public void Configure(EntityTypeBuilder<EducationRecord> b)
    {
        b.ToTable("Education", "family");
        b.Property(x => x.InstitutionName).HasMaxLength(200).IsRequired();
        b.Property(x => x.GradeOrProgram).HasMaxLength(100).IsRequired();
        b.Property(x => x.AcademicYear).HasMaxLength(30).IsRequired();
        b.Property(x => x.RollNumber).HasMaxLength(50);
        b.Property(x => x.TeacherContactName).HasMaxLength(150);
        b.Property(x => x.TeacherContactPhone).HasMaxLength(25);
        b.Property(x => x.ExamScheduleJson).HasColumnType("nvarchar(max)");
        b.Property(x => x.TermFeeAmount).HasPrecision(14, 2);
        b.Property(x => x.ReportCardSummary).HasMaxLength(2000);
        b.Property(x => x.Extracurriculars).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.Member).WithMany(m => m.EducationRecords).HasForeignKey(x => x.MemberId);
    }
}

// =========================================================================
// Schema 2: finance
// =========================================================================
public sealed class ExpenseTypeConfig : IEntityTypeConfiguration<ExpenseType>
{
    public void Configure(EntityTypeBuilder<ExpenseType> b)
    {
        b.ToTable("ExpenseTypes", "finance");
        b.Property(x => x.Name).HasMaxLength(120).IsRequired();
        b.Property(x => x.NormalizedName).HasMaxLength(120).IsRequired();
        b.Property(x => x.Category).HasMaxLength(80);
        b.Property(x => x.IconName).HasMaxLength(60);
        b.Property(x => x.ColorHex).HasMaxLength(16);
        b.HasIndex(x => new { x.FamilyId, x.NormalizedName }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => new { x.FamilyId, x.IsActive, x.UsageCount });
    }
}

public sealed class ExpenseConfig : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> b)
    {
        b.ToTable("Expenses", "finance");
        b.Property(x => x.Amount).HasPrecision(14, 2);
        b.Property(x => x.FrequencyType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.PaymentMode).HasMaxLength(50);
        b.Property(x => x.ReferenceId).HasMaxLength(120);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.ExpenseType).WithMany(t => t.Expenses).HasForeignKey(x => x.ExpenseTypeId);
        b.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.ExpenseDate });
    }
}

public sealed class PurchaseConfig : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> b)
    {
        b.ToTable("Purchases", "finance");
        b.Property(x => x.ItemName).HasMaxLength(250).IsRequired();
        b.Property(x => x.Category).HasMaxLength(100).IsRequired();
        b.Property(x => x.PurchaseChannel).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.StoreOrPlatform).HasMaxLength(150).IsRequired();
        b.Property(x => x.OrderNumber).HasMaxLength(120);
        b.Property(x => x.Amount).HasPrecision(14, 2);
        b.Property(x => x.PaymentMode).HasMaxLength(50);
        b.Property(x => x.InvoiceUrl).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.PurchasedByMember).WithMany().HasForeignKey(x => x.PurchasedByMemberId);
        b.HasOne(x => x.LinkedAppliance).WithMany().HasForeignKey(x => x.LinkedApplianceId);
        b.HasIndex(x => new { x.FamilyId, x.PurchaseDate, x.PurchaseChannel });
    }
}

public sealed class MonthlyBudgetConfig : IEntityTypeConfiguration<MonthlyBudget>
{
    public void Configure(EntityTypeBuilder<MonthlyBudget> b)
    {
        b.ToTable("MonthlyBudgets", "finance");
        b.Property(x => x.PlannedAmount).HasPrecision(14, 2);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.ExpenseType).WithMany(t => t.MonthlyBudgets).HasForeignKey(x => x.ExpenseTypeId);
        b.HasIndex(x => new { x.FamilyId, x.Year, x.Month, x.ExpenseTypeId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public sealed class MonthlyBudgetItemConfig : IEntityTypeConfiguration<MonthlyBudgetItem>
{
    public void Configure(EntityTypeBuilder<MonthlyBudgetItem> b)
    {
        b.ToTable("MonthlyBudgetItems", "finance");
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Category).HasMaxLength(40).IsRequired();
        b.Property(x => x.DueAmount).HasPrecision(14, 2);
        b.Property(x => x.AmountPaid).HasPrecision(14, 2);
        b.Property(x => x.IsPaid).HasDefaultValue(false).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasIndex(x => new { x.FamilyId, x.Year, x.Month, x.Category });
    }
}

public sealed class MonthlySubscriptionConfig : IEntityTypeConfiguration<MonthlySubscription>
{
    public void Configure(EntityTypeBuilder<MonthlySubscription> b)
    {
        b.ToTable("MonthlySubscriptions", "finance");
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Category).HasMaxLength(40).IsRequired();
        b.Property(x => x.Provider).HasMaxLength(150);
        b.Property(x => x.Amount).HasPrecision(14, 2);
        b.Property(x => x.BillingDay).HasDefaultValue(1).IsRequired();
        b.Property(x => x.PaymentMode).HasMaxLength(50);
        b.Property(x => x.IsAutoPay).HasDefaultValue(false).IsRequired();
        b.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasIndex(x => new { x.FamilyId, x.IsActive, x.Category });
    }
}

public sealed class LendTransactionConfig : IEntityTypeConfiguration<LendTransaction>
{
    public void Configure(EntityTypeBuilder<LendTransaction> b)
    {
        b.ToTable("LendTransactions", "finance");
        b.Property(x => x.PersonName).HasMaxLength(150).IsRequired();
        b.Property(x => x.PersonPhone).HasMaxLength(25);
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.PrincipalAmount).HasPrecision(14, 2);
        b.Property(x => x.PaidAmount).HasPrecision(14, 2);
        b.Property(x => x.InterestRatePercent).HasPrecision(6, 3);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasIndex(x => new { x.FamilyId, x.Status, x.DueDate });
    }
}

public sealed class LendRepaymentConfig : IEntityTypeConfiguration<LendRepayment>
{
    public void Configure(EntityTypeBuilder<LendRepayment> b)
    {
        b.ToTable("LendRepayments", "finance");
        b.Property(x => x.Amount).HasPrecision(14, 2);
        b.Property(x => x.PaymentMode).HasMaxLength(50);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.LendTransaction).WithMany(t => t.Repayments).HasForeignKey(x => x.LendTransactionId);
    }
}

// =========================================================================
// Schema 3: loans
// =========================================================================
public sealed class LoanAccountConfig : IEntityTypeConfiguration<LoanAccount>
{
    public void Configure(EntityTypeBuilder<LoanAccount> b)
    {
        b.ToTable("LoanAccounts", "loans");
        b.Property(x => x.LoanType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.LenderName).HasMaxLength(180).IsRequired();
        b.Property(x => x.AccountNumber).HasMaxLength(1024).IsRequired(); // Encrypted
        b.Property(x => x.AccountNumberLast4).HasMaxLength(8).IsRequired();
        b.Property(x => x.PrincipalAmount).HasPrecision(16, 2);
        b.Property(x => x.InterestRatePercent).HasPrecision(6, 3);
        b.Property(x => x.InterestType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.EmiAmount).HasPrecision(14, 2);
        b.Property(x => x.OutstandingBalance).HasPrecision(16, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.FamilyMember).WithMany().HasForeignKey(x => x.FamilyMemberId);
        b.HasIndex(x => new { x.FamilyId, x.Status, x.EmiDueDay });
    }
}

public sealed class GoldLoanDetailConfig : IEntityTypeConfiguration<GoldLoanDetail>
{
    public void Configure(EntityTypeBuilder<GoldLoanDetail> b)
    {
        b.ToTable("GoldLoanDetails", "loans");
        b.Property(x => x.PledgedGoldWeightGrams).HasPrecision(10, 3);
        b.Property(x => x.GoldPurity).HasMaxLength(20).IsRequired();
        b.Property(x => x.ItemDescription).HasMaxLength(500).IsRequired();
        b.Property(x => x.ReceiptNumber).HasMaxLength(1024); // Encrypted
        b.Property(x => x.ValuationAmount).HasPrecision(14, 2);
        b.Property(x => x.InterestPaymentFrequency).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.LoanAccount).WithOne(l => l.GoldLoanDetail).HasForeignKey<GoldLoanDetail>(x => x.LoanAccountId);
        b.HasIndex(x => new { x.FamilyId, x.LoanAccountId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public sealed class EmiPaymentConfig : IEntityTypeConfiguration<EmiPayment>
{
    public void Configure(EntityTypeBuilder<EmiPayment> b)
    {
        b.ToTable("EmiPayments", "loans");
        b.Property(x => x.EmiAmount).HasPrecision(14, 2);
        b.Property(x => x.PrincipalComponent).HasPrecision(14, 2);
        b.Property(x => x.InterestComponent).HasPrecision(14, 2);
        b.Property(x => x.PaidAmount).HasPrecision(14, 2);
        b.Property(x => x.PrepaymentAmount).HasPrecision(14, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.PaymentReference).HasMaxLength(120);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.LoanAccount).WithMany(l => l.EmiPayments).HasForeignKey(x => x.LoanAccountId);
        b.HasIndex(x => new { x.FamilyId, x.DueDate, x.Status });
    }
}

public sealed class CreditCardConfig : IEntityTypeConfiguration<CreditCard>
{
    public void Configure(EntityTypeBuilder<CreditCard> b)
    {
        b.ToTable("CreditCards", "loans");
        b.Property(x => x.BankName).HasMaxLength(150).IsRequired();
        b.Property(x => x.CardName).HasMaxLength(150).IsRequired();
        b.Property(x => x.CardLast4).HasMaxLength(8).IsRequired();
        b.Property(x => x.CreditLimit).HasPrecision(16, 2);
        b.Property(x => x.TotalOutstanding).HasPrecision(16, 2);
        b.Property(x => x.MonthlyEmiAmount).HasPrecision(14, 2);
        b.Property(x => x.MinimumAmountDue).HasPrecision(14, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.FamilyMember).WithMany().HasForeignKey(x => x.FamilyMemberId);
        b.HasIndex(x => new { x.FamilyId, x.Status, x.CurrentDueDate });
    }
}

public sealed class CreditCardStatementConfig : IEntityTypeConfiguration<CreditCardStatement>
{
    public void Configure(EntityTypeBuilder<CreditCardStatement> b)
    {
        b.ToTable("CreditCardStatements", "loans");
        b.Property(x => x.TotalAmountDue).HasPrecision(16, 2);
        b.Property(x => x.MinimumAmountDue).HasPrecision(14, 2);
        b.Property(x => x.MonthlyEmiAmount).HasPrecision(14, 2);
        b.Property(x => x.PaidAmount).HasPrecision(16, 2);
        b.Property(x => x.CreditLimitSnapshot).HasPrecision(16, 2);
        b.Property(x => x.AvailableCreditSnapshot).HasPrecision(16, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.SourceFileName).HasMaxLength(260);
        b.Property(x => x.ParsedSummaryJson).HasColumnType("nvarchar(max)");
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.CreditCard).WithMany(c => c.Statements).HasForeignKey(x => x.CreditCardId);
        b.HasIndex(x => new { x.FamilyId, x.CreditCardId, x.StatementDate });
    }
}

// =========================================================================
// Schema 4: insurance
// =========================================================================
public sealed class InsurancePolicyConfig : IEntityTypeConfiguration<InsurancePolicy>
{
    public void Configure(EntityTypeBuilder<InsurancePolicy> b)
    {
        b.ToTable("Policies", "insurance");
        b.Property(x => x.PolicyType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Provider).HasMaxLength(180).IsRequired();
        b.Property(x => x.PolicyNumber).HasMaxLength(1024).IsRequired(); // Encrypted
        b.Property(x => x.PolicyNumberLast4).HasMaxLength(8).IsRequired();
        b.Property(x => x.NomineeName).HasMaxLength(150);
        b.Property(x => x.SumAssured).HasPrecision(16, 2);
        b.Property(x => x.PremiumAmount).HasPrecision(14, 2);
        b.Property(x => x.PaymentFrequency).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.DocumentUrl).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.InsuredMember).WithMany().HasForeignKey(x => x.InsuredMemberId);
        b.HasOne(x => x.AgentContact).WithMany().HasForeignKey(x => x.AgentContactId);
        b.HasIndex(x => new { x.FamilyId, x.RenewalDueDate, x.Status });
    }
}

// =========================================================================
// Schema 5: wealth
// =========================================================================
public sealed class BankAccountConfig : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> b)
    {
        b.ToTable("BankAccounts", "wealth");
        b.Property(x => x.BankName).HasMaxLength(180).IsRequired();
        b.Property(x => x.AccountType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.AccountNumber).HasMaxLength(1024).IsRequired(); // Encrypted
        b.Property(x => x.AccountNumberLast4).HasMaxLength(8).IsRequired();
        b.Property(x => x.Ifsc).HasMaxLength(20).IsRequired();
        b.Property(x => x.Branch).HasMaxLength(180);
        b.Property(x => x.CustomerId).HasMaxLength(1024); // Encrypted
        b.Property(x => x.NomineeName).HasMaxLength(150);
        b.Property(x => x.CurrentBalance).HasPrecision(16, 2);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.FamilyMember).WithMany().HasForeignKey(x => x.FamilyMemberId);
    }
}

public sealed class InvestmentConfig : IEntityTypeConfiguration<Investment>
{
    public void Configure(EntityTypeBuilder<Investment> b)
    {
        b.ToTable("Investments", "wealth");
        b.Property(x => x.AssetType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.InstitutionOrPlatform).HasMaxLength(180).IsRequired();
        b.Property(x => x.FolioOrAccountRef).HasMaxLength(1024); // Encrypted
        b.Property(x => x.InvestedAmount).HasPrecision(16, 2);
        b.Property(x => x.CurrentValue).HasPrecision(16, 2);
        b.Property(x => x.InterestRatePercent).HasPrecision(6, 3);
        b.Property(x => x.NomineeName).HasMaxLength(150);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.FamilyMember).WithMany().HasForeignKey(x => x.FamilyMemberId);
        b.HasIndex(x => new { x.FamilyId, x.AssetType, x.MaturityDate });
    }
}

public sealed class ChitFundConfig : IEntityTypeConfiguration<ChitFund>
{
    public void Configure(EntityTypeBuilder<ChitFund> b)
    {
        b.ToTable("ChitFunds", "wealth");
        b.Property(x => x.ChitName).HasMaxLength(150).IsRequired();
        b.Property(x => x.OrganizerName).HasMaxLength(150);
        b.Property(x => x.OrganizerPhone).HasMaxLength(25);
        b.Property(x => x.TotalChitValue).HasPrecision(16, 2);
        b.Property(x => x.BaseMonthlyAmount).HasPrecision(14, 2);
        b.Property(x => x.PaymentIntervalMonths).HasDefaultValue(1).IsRequired();
        b.Property(x => x.ShareMethod).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.MyTakenAmount).HasPrecision(16, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2048); // Encrypted
        b.HasOne(x => x.FamilyMember).WithMany().HasForeignKey(x => x.FamilyMemberId);
        b.HasIndex(x => new { x.FamilyId, x.Status });
    }
}

public sealed class ChitFundPaymentConfig : IEntityTypeConfiguration<ChitFundPayment>
{
    public void Configure(EntityTypeBuilder<ChitFundPayment> b)
    {
        b.ToTable("ChitFundPayments", "wealth");
        b.Property(x => x.WinnerName).HasMaxLength(150);
        b.Property(x => x.CallAmount).HasPrecision(14, 2);
        b.Property(x => x.PayoutAmount).HasPrecision(16, 2);
        b.Property(x => x.ShareAmount).HasPrecision(14, 2);
        b.Property(x => x.PayableAmount).HasPrecision(14, 2);
        b.Property(x => x.PaidAmount).HasPrecision(14, 2);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.ChitFund).WithMany(c => c.Payments).HasForeignKey(x => x.ChitFundId);
        b.HasIndex(x => new { x.FamilyId, x.ChitFundId, x.MonthNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

// =========================================================================
// Schema 6: vehicles
// =========================================================================
public sealed class VehicleConfig : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> b)
    {
        b.ToTable("Vehicles", "vehicles");
        b.Property(x => x.VehicleType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Make).HasMaxLength(100).IsRequired();
        b.Property(x => x.Model).HasMaxLength(120).IsRequired();
        b.Property(x => x.RegistrationNumber).HasMaxLength(30);
        b.Property(x => x.PurchasePrice).HasPrecision(14, 2);
        b.Property(x => x.EstimatedResalePrice).HasPrecision(14, 2);
        b.Property(x => x.FuelType).HasMaxLength(30);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.PrimaryOwnerMember).WithMany().HasForeignKey(x => x.PrimaryOwnerMemberId);
    }
}

public sealed class VehicleMaintenanceLogConfig : IEntityTypeConfiguration<VehicleMaintenanceLog>
{
    public void Configure(EntityTypeBuilder<VehicleMaintenanceLog> b)
    {
        b.ToTable("MaintenanceLogs", "vehicles");
        b.Property(x => x.ServiceType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Cost).HasPrecision(14, 2);
        b.Property(x => x.InvoiceUrl).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.Vehicle).WithMany(v => v.MaintenanceLogs).HasForeignKey(x => x.VehicleId);
        b.HasOne(x => x.ServiceProvider).WithMany().HasForeignKey(x => x.ServiceProviderId);
    }
}

// =========================================================================
// Schema 7: home
// =========================================================================
public sealed class ApplianceConfig : IEntityTypeConfiguration<Appliance>
{
    public void Configure(EntityTypeBuilder<Appliance> b)
    {
        b.ToTable("Appliances", "home");
        b.Property(x => x.Name).HasMaxLength(180).IsRequired();
        b.Property(x => x.Category).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Brand).HasMaxLength(100);
        b.Property(x => x.ModelNumber).HasMaxLength(100);
        b.Property(x => x.SerialNumber).HasMaxLength(120);
        b.Property(x => x.RoomLocation).HasMaxLength(100);
        b.Property(x => x.PurchasePrice).HasPrecision(14, 2);
        b.Property(x => x.InvoiceUrl).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.ServiceProvider).WithMany().HasForeignKey(x => x.ServiceProviderId);
    }
}

public sealed class ApplianceServiceLogConfig : IEntityTypeConfiguration<ApplianceServiceLog>
{
    public void Configure(EntityTypeBuilder<ApplianceServiceLog> b)
    {
        b.ToTable("ApplianceServiceLogs", "home");
        b.Property(x => x.Description).HasMaxLength(500).IsRequired();
        b.Property(x => x.Cost).HasPrecision(14, 2);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.Appliance).WithMany(a => a.ServiceLogs).HasForeignKey(x => x.ApplianceId);
        b.HasOne(x => x.ServiceProvider).WithMany().HasForeignKey(x => x.ServiceProviderId);
    }
}

public sealed class ElectricityBillConfig : IEntityTypeConfiguration<ElectricityBill>
{
    public void Configure(EntityTypeBuilder<ElectricityBill> b)
    {
        b.ToTable("ElectricityBills", "home");
        b.Property(x => x.ConsumerNumber).HasMaxLength(60);
        b.Property(x => x.UnitsConsumed).HasPrecision(10, 2);
        b.Property(x => x.BillAmount).HasPrecision(14, 2);
        b.Property(x => x.ElectricalMaintenanceCost).HasPrecision(14, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasIndex(x => new { x.FamilyId, x.BillingYear, x.BillingMonth });
    }
}

public sealed class SolarLogConfig : IEntityTypeConfiguration<SolarLog>
{
    public void Configure(EntityTypeBuilder<SolarLog> b)
    {
        b.ToTable("SolarLogs", "home");
        b.Property(x => x.LogType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.UnitsGeneratedKwh).HasPrecision(10, 2);
        b.Property(x => x.UnitsExportedKwh).HasPrecision(10, 2);
        b.Property(x => x.InverterStatus).HasMaxLength(120);
        b.Property(x => x.MaintenanceCost).HasPrecision(14, 2);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.TechnicianContact).WithMany().HasForeignKey(x => x.TechnicianContactId);
        b.HasIndex(x => new { x.FamilyId, x.LogDate, x.LogType });
    }
}

// =========================================================================
// Schema 8: property
// =========================================================================
public sealed class PropertyAssetConfig : IEntityTypeConfiguration<PropertyAsset>
{
    public void Configure(EntityTypeBuilder<PropertyAsset> b)
    {
        b.ToTable("Properties", "property");
        b.Property(x => x.Name).HasMaxLength(180).IsRequired();
        b.Property(x => x.PropertyType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Address).HasMaxLength(500).IsRequired();
        b.Property(x => x.AreaSqFt).HasPrecision(12, 2);
        b.Property(x => x.SurveyOrPlotNumber).HasMaxLength(100);
        b.Property(x => x.PurchasePrice).HasPrecision(16, 2);
        b.Property(x => x.CurrentEstimatedValue).HasPrecision(16, 2);
        b.Property(x => x.AnnualPropertyTax).HasPrecision(14, 2);
        b.Property(x => x.OwnershipNotes).HasMaxLength(1000);
        b.Property(x => x.Notes).HasMaxLength(1500);
    }
}

public sealed class PropertyLeaseConfig : IEntityTypeConfiguration<PropertyLease>
{
    public void Configure(EntityTypeBuilder<PropertyLease> b)
    {
        b.ToTable("Leases", "property");
        b.Property(x => x.TenantName).HasMaxLength(150).IsRequired();
        b.Property(x => x.TenantPhone).HasMaxLength(25);
        b.Property(x => x.TenantIdRef).HasMaxLength(1024); // Encrypted
        b.Property(x => x.SecurityDeposit).HasPrecision(14, 2);
        b.Property(x => x.MonthlyRent).HasPrecision(14, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasOne(x => x.Property).WithMany(p => p.Leases).HasForeignKey(x => x.PropertyId);
    }
}

public sealed class PropertyTransactionConfig : IEntityTypeConfiguration<PropertyTransaction>
{
    public void Configure(EntityTypeBuilder<PropertyTransaction> b)
    {
        b.ToTable("RentAndExpenseLogs", "property");
        b.Property(x => x.TransactionType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Amount).HasPrecision(14, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.Property).WithMany(p => p.Transactions).HasForeignKey(x => x.PropertyId);
        b.HasOne(x => x.Lease).WithMany(l => l.Transactions).HasForeignKey(x => x.LeaseId);
    }
}

public sealed class ConstructionProjectConfig : IEntityTypeConfiguration<ConstructionProject>
{
    public void Configure(EntityTypeBuilder<ConstructionProject> b)
    {
        b.ToTable("ConstructionProjects", "property");
        b.Property(x => x.ProjectName).HasMaxLength(180).IsRequired();
        b.Property(x => x.ProjectType).HasConversion<string>().HasMaxLength(40);
        b.Property(x => x.Location).HasMaxLength(300);
        b.Property(x => x.ContractorName).HasMaxLength(150);
        b.Property(x => x.ContractorPhone).HasMaxLength(25);
        b.Property(x => x.EngineerOrArchitect).HasMaxLength(150);
        b.Property(x => x.AreaSqFt).HasPrecision(12, 2);
        b.Property(x => x.BudgetAmount).HasPrecision(16, 2);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2000);
        b.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId);
        b.HasIndex(x => new { x.FamilyId, x.Status });
    }
}

public sealed class ConstructionExpenseConfig : IEntityTypeConfiguration<ConstructionExpense>
{
    public void Configure(EntityTypeBuilder<ConstructionExpense> b)
    {
        b.ToTable("ConstructionExpenses", "property");
        b.Property(x => x.Category).HasMaxLength(60).IsRequired();
        b.Property(x => x.Stage).HasMaxLength(80);
        b.Property(x => x.Description).HasMaxLength(250).IsRequired();
        b.Property(x => x.VendorOrWorker).HasMaxLength(150);
        b.Property(x => x.Quantity).HasPrecision(12, 3);
        b.Property(x => x.Unit).HasMaxLength(30);
        b.Property(x => x.UnitRate).HasPrecision(14, 2);
        b.Property(x => x.Amount).HasPrecision(16, 2);
        b.Property(x => x.PaidAmount).HasPrecision(16, 2);
        b.Property(x => x.PaymentMode).HasMaxLength(40);
        b.Property(x => x.PaidBy).HasMaxLength(80);
        b.Property(x => x.BillNumber).HasMaxLength(80);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.Project).WithMany(p => p.Expenses).HasForeignKey(x => x.ProjectId);
        b.HasIndex(x => new { x.FamilyId, x.ProjectId, x.ExpenseDate });
    }
}

// =========================================================================
// Schema 9: nutri
// =========================================================================
public sealed class MemberNutritionProfileConfig : IEntityTypeConfiguration<MemberNutritionProfile>
{
    public void Configure(EntityTypeBuilder<MemberNutritionProfile> b)
    {
        b.ToTable("MemberNutritionProfiles", "nutri");
        b.Property(x => x.DailyActivityLevel).HasMaxLength(50).IsRequired();
        b.Property(x => x.CookedRicePortion).HasMaxLength(60).IsRequired();
        b.Property(x => x.MilletDosaCount).HasMaxLength(60).IsRequired();
        b.Property(x => x.DailyWaterTargetLiters).HasPrecision(4, 2);
        b.Property(x => x.DietaryNotes).HasMaxLength(1000);
        b.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.MemberId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public sealed class WeeklyMealPlanItemConfig : IEntityTypeConfiguration<WeeklyMealPlanItem>
{
    public void Configure(EntityTypeBuilder<WeeklyMealPlanItem> b)
    {
        b.ToTable("WeeklyMealPlanItems", "nutri");
        b.Property(x => x.DayOfWeek).HasMaxLength(20).IsRequired();
        b.Property(x => x.MealType).HasMaxLength(60).IsRequired();
        b.Property(x => x.TimeWindow).HasMaxLength(50).IsRequired();
        b.Property(x => x.MenuTitle).HasMaxLength(200).IsRequired();
        b.Property(x => x.DetailedDescription).HasMaxLength(1000);
        b.Property(x => x.PrimaryGrainOrMillet).HasMaxLength(100);
        b.Property(x => x.KeeraiOrVegType).HasMaxLength(100);
        b.Property(x => x.ProteinSource).HasMaxLength(100);
        b.Property(x => x.PrepInstructions).HasMaxLength(1500);
        b.Property(x => x.CollagenVitCTag).HasMaxLength(120);
        b.HasIndex(x => new { x.FamilyId, x.DayIndex, x.MealOrder });
    }
}

public sealed class DailyNutritionLogConfig : IEntityTypeConfiguration<DailyNutritionLog>
{
    public void Configure(EntityTypeBuilder<DailyNutritionLog> b)
    {
        b.ToTable("DailyNutritionLogs", "nutri");
        b.Property(x => x.MealType).HasMaxLength(60).IsRequired();
        b.Property(x => x.FoodDescription).HasMaxLength(500).IsRequired();
        b.Property(x => x.ProteinGrams).HasPrecision(7, 2);
        b.Property(x => x.CarbsGrams).HasPrecision(7, 2);
        b.Property(x => x.FatGrams).HasPrecision(7, 2);
        b.Property(x => x.FiberGrams).HasPrecision(7, 2);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId);
        b.HasOne(x => x.MealPlanItem).WithMany().HasForeignKey(x => x.MealPlanItemId);
        b.HasIndex(x => new { x.FamilyId, x.MemberId, x.LogDate });
    }
}

public sealed class KitchenInwardGroceryConfig : IEntityTypeConfiguration<KitchenInwardGrocery>
{
    public void Configure(EntityTypeBuilder<KitchenInwardGrocery> b)
    {
        b.ToTable("KitchenInwardGroceries", "nutri");
        b.Property(x => x.ItemName).HasMaxLength(150).IsRequired();
        b.Property(x => x.Category).HasMaxLength(100).IsRequired();
        b.Property(x => x.Quantity).HasPrecision(10, 2);
        b.Property(x => x.Unit).HasMaxLength(50).IsRequired();
        b.Property(x => x.FarmSourceModule).HasMaxLength(100);
        b.Property(x => x.EstimatedCost).HasPrecision(12, 2);
        b.Property(x => x.Status).HasMaxLength(50).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(500);
    }
}

public sealed class DietaryGuidelineConfig : IEntityTypeConfiguration<DietaryGuideline>
{
    public void Configure(EntityTypeBuilder<DietaryGuideline> b)
    {
        b.ToTable("DietaryGuidelines", "nutri");
        b.Property(x => x.Topic).HasMaxLength(150).IsRequired();
        b.Property(x => x.Category).HasMaxLength(100).IsRequired();
        b.Property(x => x.KeyTakeaways).HasColumnType("nvarchar(max)").IsRequired();
    }
}

// =========================================================================
// Schema 10: directory
// =========================================================================
public sealed class DirectoryContactConfig : IEntityTypeConfiguration<DirectoryContact>
{
    public void Configure(EntityTypeBuilder<DirectoryContact> b)
    {
        b.ToTable("Contacts", "directory");
        b.Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Property(x => x.Role).HasConversion<string>().HasMaxLength(40);
        b.Property(x => x.CompanyName).HasMaxLength(180);
        b.Property(x => x.Phone).HasMaxLength(25).IsRequired();
        b.Property(x => x.AlternatePhone).HasMaxLength(25);
        b.Property(x => x.Email).HasMaxLength(200);
        b.Property(x => x.Location).HasMaxLength(200);
        b.Property(x => x.Rating).HasPrecision(2, 1);
        b.Property(x => x.Notes).HasMaxLength(1500);
        b.HasIndex(x => new { x.FamilyId, x.Role, x.IsPreferred });
    }
}

// =========================================================================
// Schema 11: memories
// =========================================================================
public sealed class FamilyTripConfig : IEntityTypeConfiguration<FamilyTrip>
{
    public void Configure(EntityTypeBuilder<FamilyTrip> b)
    {
        b.ToTable("Trips", "memories");
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Destination).HasMaxLength(200).IsRequired();
        b.Property(x => x.BudgetAmount).HasPrecision(14, 2);
        b.Property(x => x.ActualSpentAmount).HasPrecision(14, 2);
        b.Property(x => x.ItineraryNotes).HasColumnType("nvarchar(max)");
        b.Property(x => x.LinkedExpenseNotes).HasMaxLength(1000);
        b.Property(x => x.CoverPhotoUrl).HasMaxLength(1000);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
    }
}

public sealed class MemoryItemConfig : IEntityTypeConfiguration<MemoryItem>
{
    public void Configure(EntityTypeBuilder<MemoryItem> b)
    {
        b.ToTable("MemoryItems", "memories");
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.Tags).HasMaxLength(500);
        b.Property(x => x.AlbumUrl).HasMaxLength(1000);
        b.Property(x => x.Location).HasMaxLength(200);
        b.HasOne(x => x.Trip).WithMany(t => t.Memories).HasForeignKey(x => x.TripId);
    }
}

// =========================================================================
// Schema 12: alerts
// =========================================================================
public sealed class ImportantDateConfig : IEntityTypeConfiguration<ImportantDate>
{
    public void Configure(EntityTypeBuilder<ImportantDate> b)
    {
        b.ToTable("ImportantDates", "alerts");
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.EventType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.EventDate });
    }
}

public sealed class ReminderConfig : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> b)
    {
        b.ToTable("Reminders", "alerts");
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasMaxLength(1000);
        b.Property(x => x.RecurrenceInterval).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Category).HasMaxLength(60).IsRequired();
        b.Property(x => x.SourceModule).HasMaxLength(60);
        b.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId);
        b.HasIndex(x => new { x.FamilyId, x.IsCompleted, x.TargetDate });
    }
}

public sealed class DevicePushTokenConfig : IEntityTypeConfiguration<DevicePushToken>
{
    public void Configure(EntityTypeBuilder<DevicePushToken> b)
    {
        b.ToTable("DevicePushTokens", "alerts");
        b.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        b.Property(x => x.DevicePlatform).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.FcmToken).HasMaxLength(512).IsRequired();
        b.Property(x => x.DeviceName).HasMaxLength(150);
        b.HasIndex(x => new { x.FamilyId, x.UserId, x.IsActive });
    }
}

// =========================================================================
// Schema 13: audit (Immutable Append-Only)
// =========================================================================
public sealed class ActivityLogConfig : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> b)
    {
        b.ToTable("ActivityLogs", "audit");
        b.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        b.Property(x => x.UserName).HasMaxLength(150);
        b.Property(x => x.Action).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Module).HasMaxLength(80).IsRequired();
        b.Property(x => x.EntityName).HasMaxLength(120);
        b.Property(x => x.EntityId).HasMaxLength(128);
        b.Property(x => x.HttpMethod).HasMaxLength(16);
        b.Property(x => x.RequestPath).HasMaxLength(500);
        b.Property(x => x.IpAddress).HasMaxLength(64);
        b.Property(x => x.UserAgent).HasMaxLength(500);
        b.Property(x => x.CorrelationId).HasMaxLength(100);
        b.Property(x => x.ChangedFieldsJson).HasColumnType("nvarchar(max)");
        b.Property(x => x.MetadataJson).HasColumnType("nvarchar(max)");
        b.HasIndex(x => new { x.FamilyId, x.OccurredAtUtc });
        b.HasIndex(x => new { x.FamilyId, x.Module, x.Action });
    }
}
