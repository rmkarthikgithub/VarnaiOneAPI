using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Wealth;

public sealed class BankAccount : BaseEntity
{
    public Guid FamilyMemberId { get; set; }
    public FamilyMember FamilyMember { get; set; } = null!;

    public string BankName { get; set; } = string.Empty;
    public BankAccountType AccountType { get; set; } = BankAccountType.Savings;

    [EncryptedColumn]
    public string AccountNumber { get; set; } = string.Empty;

    public string AccountNumberLast4 { get; set; } = string.Empty;

    public string Ifsc { get; set; } = string.Empty;
    public string? Branch { get; set; }

    [EncryptedColumn]
    public string? CustomerId { get; set; }

    public string? NomineeName { get; set; }
    public decimal CurrentBalance { get; set; }
    public bool IsPrimary { get; set; }

    [EncryptedColumn]
    public string? Notes { get; set; }
}

public sealed class Investment : BaseEntity
{
    public Guid FamilyMemberId { get; set; }
    public FamilyMember FamilyMember { get; set; } = null!;

    public InvestmentAssetType AssetType { get; set; } = InvestmentAssetType.FixedDeposit;
    public string InstitutionOrPlatform { get; set; } = string.Empty;

    [EncryptedColumn]
    public string? FolioOrAccountRef { get; set; }

    public decimal InvestedAmount { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal? InterestRatePercent { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? MaturityDate { get; set; }
    public string? NomineeName { get; set; }
    public InvestmentStatus Status { get; set; } = InvestmentStatus.Active;

    [EncryptedColumn]
    public string? Notes { get; set; }
}
