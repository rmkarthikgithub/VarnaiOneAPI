using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Loans;

public sealed class LoanAccount : BaseEntity
{
    public Guid? FamilyMemberId { get; set; }
    public FamilyMember? FamilyMember { get; set; }

    public LoanType LoanType { get; set; } = LoanType.Personal;
    public string LenderName { get; set; } = string.Empty;

    [EncryptedColumn]
    public string AccountNumber { get; set; } = string.Empty;

    public string AccountNumberLast4 { get; set; } = string.Empty;

    public decimal PrincipalAmount { get; set; }
    public decimal InterestRatePercent { get; set; }
    public InterestType InterestType { get; set; } = InterestType.Reducing;
    public int TenureMonths { get; set; }
    public decimal EmiAmount { get; set; }
    public int EmiDueDay { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal OutstandingBalance { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    [EncryptedColumn]
    public string? Notes { get; set; }

    public GoldLoanDetail? GoldLoanDetail { get; set; }
    public ICollection<EmiPayment> EmiPayments { get; set; } = [];
}

public sealed class GoldLoanDetail : BaseEntity
{
    public Guid LoanAccountId { get; set; }
    public LoanAccount LoanAccount { get; set; } = null!;

    public decimal PledgedGoldWeightGrams { get; set; }
    public string GoldPurity { get; set; } = "22K";
    public string ItemDescription { get; set; } = string.Empty;

    [EncryptedColumn]
    public string? ReceiptNumber { get; set; }

    public decimal ValuationAmount { get; set; }
    public PaymentFrequency InterestPaymentFrequency { get; set; } = PaymentFrequency.Monthly;
    public DateOnly RenewalOrMaturityDate { get; set; }
    public string? Notes { get; set; }
}

public sealed class EmiPayment : BaseEntity
{
    public Guid LoanAccountId { get; set; }
    public LoanAccount LoanAccount { get; set; } = null!;

    public int InstallmentNumber { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal EmiAmount { get; set; }
    public decimal PrincipalComponent { get; set; }
    public decimal InterestComponent { get; set; }
    public DateOnly? PaidDate { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal PrepaymentAmount { get; set; }
    public EmiPaymentStatus Status { get; set; } = EmiPaymentStatus.Pending;
    public string? PaymentReference { get; set; }
    public string? Notes { get; set; }
}

public sealed class CreditCard : BaseEntity
{
    public Guid? FamilyMemberId { get; set; }
    public FamilyMember? FamilyMember { get; set; }

    public string BankName { get; set; } = string.Empty;
    public string CardName { get; set; } = string.Empty;
    public string CardLast4 { get; set; } = string.Empty;

    public decimal CreditLimit { get; set; }
    public int StatementDay { get; set; } = 1;
    public int DueDay { get; set; } = 20;

    public decimal TotalOutstanding { get; set; }
    public decimal MonthlyEmiAmount { get; set; }
    public decimal MinimumAmountDue { get; set; }
    public DateOnly? CurrentDueDate { get; set; }
    public DateOnly? LastStatementDate { get; set; }
    public int? RewardPoints { get; set; }
    public CreditCardStatus Status { get; set; } = CreditCardStatus.Active;

    [EncryptedColumn]
    public string? Notes { get; set; }

    public ICollection<CreditCardStatement> Statements { get; set; } = [];
}

public sealed class CreditCardStatement : BaseEntity
{
    public Guid CreditCardId { get; set; }
    public CreditCard CreditCard { get; set; } = null!;

    public DateOnly StatementDate { get; set; }
    public DateOnly? BillingPeriodStart { get; set; }
    public DateOnly? BillingPeriodEnd { get; set; }
    public DateOnly? PaymentDueDate { get; set; }

    public decimal TotalAmountDue { get; set; }
    public decimal MinimumAmountDue { get; set; }
    public decimal MonthlyEmiAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateOnly? PaidDate { get; set; }

    public decimal? CreditLimitSnapshot { get; set; }
    public decimal? AvailableCreditSnapshot { get; set; }

    public CreditCardStatementStatus Status { get; set; } = CreditCardStatementStatus.Unpaid;
    public string? SourceFileName { get; set; }
    public string? ParsedSummaryJson { get; set; }
    public string? Notes { get; set; }
}
