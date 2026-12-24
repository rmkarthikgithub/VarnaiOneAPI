using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Directory;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Home;

public sealed class Appliance : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ApplianceCategory Category { get; set; } = ApplianceCategory.Electronics;
    public string? Brand { get; set; }
    public string? ModelNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? RoomLocation { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateOnly? WarrantyExpiryDate { get; set; }
    public DateOnly? LastServiceDate { get; set; }
    public DateOnly? NextElectricalServiceDate { get; set; }

    public Guid? ServiceProviderId { get; set; }
    public DirectoryContact? ServiceProvider { get; set; }

    public string? InvoiceUrl { get; set; }
    public string? Notes { get; set; }

    public ICollection<ApplianceServiceLog> ServiceLogs { get; set; } = [];
}

public sealed class ApplianceServiceLog : BaseEntity
{
    public Guid ApplianceId { get; set; }
    public Appliance Appliance { get; set; } = null!;

    public DateOnly ServiceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    public Guid? ServiceProviderId { get; set; }
    public DirectoryContact? ServiceProvider { get; set; }

    public DateOnly? NextServiceDate { get; set; }
    public string? Notes { get; set; }
}

public sealed class ElectricityBill : BaseEntity
{
    public int BillingYear { get; set; }
    public int BillingMonth { get; set; }
    public string? ConsumerNumber { get; set; }
    public decimal UnitsConsumed { get; set; }
    public decimal BillAmount { get; set; }
    public decimal ElectricalMaintenanceCost { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateOnly? PaidDate { get; set; }
    public BillStatus Status { get; set; } = BillStatus.Pending;
    public string? Notes { get; set; }
}

public sealed class SolarLog : BaseEntity
{
    public DateOnly LogDate { get; set; }
    public SolarLogType LogType { get; set; } = SolarLogType.Generation;
    public decimal? UnitsGeneratedKwh { get; set; }
    public decimal? UnitsExportedKwh { get; set; }
    public string? InverterStatus { get; set; }
    public decimal MaintenanceCost { get; set; }

    public Guid? TechnicianContactId { get; set; }
    public DirectoryContact? TechnicianContact { get; set; }

    public DateOnly? NextServiceDate { get; set; }
    public string? Notes { get; set; }
}
