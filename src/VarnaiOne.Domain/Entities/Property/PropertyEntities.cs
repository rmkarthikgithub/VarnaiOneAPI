using VarnaiOne.Domain.Attributes;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Property;

public sealed class PropertyAsset : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public PropertyType PropertyType { get; set; } = PropertyType.House;
    public string Address { get; set; } = string.Empty;
    public decimal? AreaSqFt { get; set; }
    public string? SurveyOrPlotNumber { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? CurrentEstimatedValue { get; set; }
    public string? OwnershipNotes { get; set; }
    public DateOnly? PropertyTaxDueDate { get; set; }
    public decimal? AnnualPropertyTax { get; set; }
    public string? Notes { get; set; }

    public ICollection<PropertyLease> Leases { get; set; } = [];
    public ICollection<PropertyTransaction> Transactions { get; set; } = [];
}

public sealed class PropertyLease : BaseEntity
{
    public Guid PropertyId { get; set; }
    public PropertyAsset Property { get; set; } = null!;

    public string TenantName { get; set; } = string.Empty;
    public string? TenantPhone { get; set; }

    [EncryptedColumn]
    public string? TenantIdRef { get; set; }

    public DateOnly LeaseStartDate { get; set; }
    public DateOnly? LeaseEndDate { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal MonthlyRent { get; set; }
    public int RentDueDay { get; set; } = 5;
    public LeaseStatus Status { get; set; } = LeaseStatus.Active;
    public string? Notes { get; set; }

    public ICollection<PropertyTransaction> Transactions { get; set; } = [];
}

public sealed class PropertyTransaction : BaseEntity
{
    public Guid PropertyId { get; set; }
    public PropertyAsset Property { get; set; } = null!;

    public Guid? LeaseId { get; set; }
    public PropertyLease? Lease { get; set; }

    public PropertyTransactionType TransactionType { get; set; } = PropertyTransactionType.RentReceived;
    public int? BillingYear { get; set; }
    public int? BillingMonth { get; set; }
    public decimal Amount { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public BillStatus Status { get; set; } = BillStatus.Paid;
    public string? Notes { get; set; }
}
