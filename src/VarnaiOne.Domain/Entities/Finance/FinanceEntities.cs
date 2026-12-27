using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Entities.Home;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Finance;

public sealed class ExpenseType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int UsageCount { get; set; }
    public bool IsActive { get; set; } = true;
    public string? IconName { get; set; }
    public string? ColorHex { get; set; }

    public ICollection<Expense> Expenses { get; set; } = [];
    public ICollection<MonthlyBudget> MonthlyBudgets { get; set; } = [];
}

public sealed class Expense : BaseEntity
{
    public Guid ExpenseTypeId { get; set; }
    public ExpenseType ExpenseType { get; set; } = null!;

    public Guid? MemberId { get; set; }
    public FamilyMember? Member { get; set; }

    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public ExpenseFrequencyType FrequencyType { get; set; } = ExpenseFrequencyType.OneTime;
    public string? PaymentMode { get; set; }
    public string? ReferenceId { get; set; }
    public string? Notes { get; set; }
}

public sealed class Purchase : BaseEntity
{
    public DateOnly PurchaseDate { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public PurchaseChannel PurchaseChannel { get; set; } = PurchaseChannel.Online;
    public string StoreOrPlatform { get; set; } = string.Empty;
    public string? OrderNumber { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMode { get; set; }

    public Guid? PurchasedByMemberId { get; set; }
    public FamilyMember? PurchasedByMember { get; set; }

    public DateOnly? ReturnWindowDate { get; set; }
    public DateOnly? WarrantyExpiryDate { get; set; }
    public string? InvoiceUrl { get; set; }

    public Guid? LinkedApplianceId { get; set; }
    public Appliance? LinkedAppliance { get; set; }

    public string? Notes { get; set; }
}

public sealed class MonthlyBudget : BaseEntity
{
    public int Year { get; set; }
    public int Month { get; set; }

    /// <summary>
    /// Null represents the overall family monthly budget cap.
    /// </summary>
    public Guid? ExpenseTypeId { get; set; }
    public ExpenseType? ExpenseType { get; set; }

    public decimal PlannedAmount { get; set; }
    public int AlertThresholdPercent { get; set; } = 80;
    public string? Notes { get; set; }
}

/// <summary>
/// Monthly mandatory &amp; custom payment checklist line (Loan EMIs synced from loans,
/// Credit Card bills, Lends, Vegetable/Shop payments, and custom monthly commitments).
/// </summary>
public sealed class MonthlyBudgetItem : BaseEntity
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// LoanEmi, CreditCard, Lend, VegetableShop, Utility, Rent, School, Insurance, Custom
    /// </summary>
    public string Category { get; set; } = "Custom";

    /// <summary>
    /// Optional reference to source record (e.g., loans.EmiPayments.Id or loans.LoanAccounts.Id or finance.LendTransactions.Id).
    /// </summary>
    public Guid? SourceEntityId { get; set; }

    public DateOnly? DueDate { get; set; }
    public decimal DueAmount { get; set; }
    public bool IsPaid { get; set; }
    public DateOnly? PaidDate { get; set; }
    public decimal AmountPaid { get; set; }
    public string? Notes { get; set; }
}

public sealed class LendTransaction : BaseEntity
{
    public string PersonName { get; set; } = string.Empty;
    public string? PersonPhone { get; set; }
    public LendTransactionType Type { get; set; } = LendTransactionType.Lent;
    public decimal PrincipalAmount { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal? InterestRatePercent { get; set; }
    public LendStatus Status { get; set; } = LendStatus.Open;
    public string? Notes { get; set; }

    public ICollection<LendRepayment> Repayments { get; set; } = [];
}

public sealed class LendRepayment : BaseEntity
{
    public Guid LendTransactionId { get; set; }
    public LendTransaction LendTransaction { get; set; } = null!;

    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMode { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Recurring monthly subscription &amp; fixed online/bill spending template
/// (e.g., Gemini monthly plan, mobile recharge, internet bill, OTT, cloud, other spendings)
/// that posts idempotently into finance.Expenses.
/// </summary>
public sealed class MonthlySubscription : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// AiPlan, MobileRecharge, Internet, Online, Ott, Other
    /// </summary>
    public string Category { get; set; } = "Online";

    public string? Provider { get; set; }
    public decimal Amount { get; set; }
    public int BillingDay { get; set; } = 1;
    public string? PaymentMode { get; set; }
    public bool IsAutoPay { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}
