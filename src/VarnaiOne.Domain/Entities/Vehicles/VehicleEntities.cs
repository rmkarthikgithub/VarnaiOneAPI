using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Directory;
using VarnaiOne.Domain.Entities.Family;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Vehicles;

public sealed class Vehicle : BaseEntity
{
    public VehicleType VehicleType { get; set; } = VehicleType.Car;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? YearOfManufacture { get; set; }
    public string? RegistrationNumber { get; set; }

    public Guid? PrimaryOwnerMemberId { get; set; }
    public FamilyMember? PrimaryOwnerMember { get; set; }

    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? EstimatedResalePrice { get; set; }
    public int? CurrentOdometerKm { get; set; }
    public DateOnly? InsuranceExpiryDate { get; set; }
    public DateOnly? PucExpiryDate { get; set; }
    public DateOnly? NextServiceDueDate { get; set; }
    public int? NextServiceDueKm { get; set; }
    public string? FuelType { get; set; }
    public string? Notes { get; set; }

    public ICollection<VehicleMaintenanceLog> MaintenanceLogs { get; set; } = [];
}

public sealed class VehicleMaintenanceLog : BaseEntity
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public DateOnly ServiceDate { get; set; }
    public VehicleServiceType ServiceType { get; set; } = VehicleServiceType.Routine;
    public int? OdometerKm { get; set; }
    public decimal Cost { get; set; }

    public Guid? ServiceProviderId { get; set; }
    public DirectoryContact? ServiceProvider { get; set; }

    public DateOnly? NextDueDate { get; set; }
    public string? InvoiceUrl { get; set; }
    public string? Notes { get; set; }
}
