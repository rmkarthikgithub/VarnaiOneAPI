using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Wealth;

public sealed class ChitFund : BaseEntity
{
    public Guid? FamilyMemberId { get; set; }
    public FamilyMember? FamilyMember { get; set; }

    public string ChitName { get; set; } = string.Empty;
    public string? OrganizerName { get; set; }
    public string? OrganizerPhone { get; set; }

    public decimal TotalChitValue { get; set; }
    public int TotalMonths { get; set; }
    public int MemberCount { get; set; }
    public bool HasAgentMonth { get; set; } = true;
    public int? AgentMonthNumber { get; set; } = 1;
    public decimal BaseMonthlyAmount { get; set; }
    public ChitShareMethod ShareMethod { get; set; } = ChitShareMethod.RemainingMembers;

    public DateOnly StartDate { get; set; }
    public int PaymentIntervalMonths { get; set; } = 1;
    public int DueDay { get; set; } = 5;
    public int? MyTakenMonthNumber { get; set; }
    public decimal? MyTakenAmount { get; set; }
    public ChitFundStatus Status { get; set; } = ChitFundStatus.Active;

    [EncryptedColumn]
    public string? Notes { get; set; }

    public ICollection<ChitFundPayment> Payments { get; set; } = [];
}

public sealed class ChitFundPayment : BaseEntity
{
    public Guid ChitFundId { get; set; }
    public ChitFund ChitFund { get; set; } = null!;

    public int MonthNumber { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsAgentMonth { get; set; }
    public string? WinnerName { get; set; }
    public bool IsTakenByMe { get; set; }

    public decimal CallAmount { get; set; }
    public decimal PayoutAmount { get; set; }
    public int EligibleShareCount { get; set; }
    public decimal ShareAmount { get; set; }
    public bool IsShareOverridden { get; set; }
    public decimal PayableAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateOnly? PaidDate { get; set; }
    public bool IsPaid { get; set; }
    public string? Notes { get; set; }
}
