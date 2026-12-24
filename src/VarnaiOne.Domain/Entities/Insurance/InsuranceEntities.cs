using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Directory;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Insurance;

public sealed class InsurancePolicy : BaseEntity
{
    public InsurancePolicyType PolicyType { get; set; } = InsurancePolicyType.Health;
    public string Provider { get; set; } = string.Empty;

    [EncryptedColumn]
    public string PolicyNumber { get; set; } = string.Empty;

    public string PolicyNumberLast4 { get; set; } = string.Empty;

    public Guid InsuredMemberId { get; set; }
    public FamilyMember InsuredMember { get; set; } = null!;

    public string? NomineeName { get; set; }
    public decimal SumAssured { get; set; }
    public decimal PremiumAmount { get; set; }
    public PaymentFrequency PaymentFrequency { get; set; } = PaymentFrequency.Yearly;
    public DateOnly StartDate { get; set; }
    public DateOnly RenewalDueDate { get; set; }

    public Guid? AgentContactId { get; set; }
    public DirectoryContact? AgentContact { get; set; }

    public string? DocumentUrl { get; set; }
    public PolicyStatus Status { get; set; } = PolicyStatus.Active;

    [EncryptedColumn]
    public string? Notes { get; set; }
}
