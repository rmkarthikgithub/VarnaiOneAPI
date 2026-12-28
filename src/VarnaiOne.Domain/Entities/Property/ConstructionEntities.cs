using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Property;

public sealed class ConstructionProject : BaseEntity
{
    public Guid? PropertyId { get; set; }
    public PropertyAsset? Property { get; set; }

    public string ProjectName { get; set; } = string.Empty;
    public BuildingProjectType ProjectType { get; set; } = BuildingProjectType.HouseConstruction;
    public string? Location { get; set; }
    public string? ContractorName { get; set; }
    public string? ContractorPhone { get; set; }
    public string? EngineerOrArchitect { get; set; }
    public decimal? AreaSqFt { get; set; }
    public decimal BudgetAmount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? TargetEndDate { get; set; }
    public DateOnly? CompletedDate { get; set; }
    public BuildingProjectStatus Status { get; set; } = BuildingProjectStatus.InProgress;
    public string? Notes { get; set; }

    public ICollection<ConstructionExpense> Expenses { get; set; } = [];
}

public sealed class ConstructionExpense : BaseEntity
{
    public Guid ProjectId { get; set; }
    public ConstructionProject Project { get; set; } = null!;

    public DateOnly ExpenseDate { get; set; }
    public string Category { get; set; } = "Materials";
    public string? Stage { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? VendorOrWorker { get; set; }
    public decimal? Quantity { get; set; }
    public string? Unit { get; set; }
    public decimal? UnitRate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public string? PaymentMode { get; set; }
    public string? PaidBy { get; set; }
    public string? BillNumber { get; set; }
    public bool IsPaid { get; set; } = true;
    public string? Notes { get; set; }
}
