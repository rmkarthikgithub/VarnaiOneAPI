using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Family;

namespace VarnaiOne.Domain.Entities.Nutri;

/// <summary>
/// Migrates and extends VarnaiAPI's dbo.FamilyNutritionProfile, linked directly to family.Members.
/// </summary>
public sealed class MemberNutritionProfile : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public string DailyActivityLevel { get; set; } = "Moderate";
    public string CookedRicePortion { get; set; } = string.Empty;
    public string MilletDosaCount { get; set; } = string.Empty;
    public int CookedChickenGrams { get; set; }
    public int CookedFishGrams { get; set; }
    public int CookedMuttonGrams { get; set; }
    public int CurdGrams { get; set; }
    public int? DailyCalorieTarget { get; set; }
    public int? DailyProteinTargetGrams { get; set; }
    public decimal? DailyWaterTargetLiters { get; set; }
    public string? DietaryNotes { get; set; }
    public bool IsCalorieRestricted { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Migrates VarnaiAPI's dbo.WeeklyMealPlanItem including Collagen + Vitamin C synergy fields.
/// </summary>
public sealed class WeeklyMealPlanItem : BaseEntity
{
    public string DayOfWeek { get; set; } = string.Empty;
    public int DayIndex { get; set; }
    public string MealType { get; set; } = string.Empty;
    public int MealOrder { get; set; }
    public string TimeWindow { get; set; } = string.Empty;
    public string MenuTitle { get; set; } = string.Empty;
    public string? DetailedDescription { get; set; }
    public string? PrimaryGrainOrMillet { get; set; }
    public string? KeeraiOrVegType { get; set; }
    public string? ProteinSource { get; set; }
    public bool IsVegetarian { get; set; } = true;
    public string? PrepInstructions { get; set; }
    public bool IsCollagenRich { get; set; }
    public bool IsVitaminCRich { get; set; }
    public string? CollagenVitCTag { get; set; }
}

/// <summary>
/// Daily meal tracking and macro/hydration log per family member.
/// </summary>
public sealed class DailyNutritionLog : BaseEntity
{
    public Guid MemberId { get; set; }
    public FamilyMember Member { get; set; } = null!;

    public DateOnly LogDate { get; set; }
    public string MealType { get; set; } = string.Empty;

    public Guid? MealPlanItemId { get; set; }
    public WeeklyMealPlanItem? MealPlanItem { get; set; }

    public string FoodDescription { get; set; } = string.Empty;
    public int? Calories { get; set; }
    public decimal? ProteinGrams { get; set; }
    public decimal? CarbsGrams { get; set; }
    public decimal? FatGrams { get; set; }
    public decimal? FiberGrams { get; set; }
    public int? WaterMl { get; set; }
    public bool WasFollowedPlan { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Migrates VarnaiAPI's dbo.KitchenFarmInwardGrocery.
/// </summary>
public sealed class KitchenInwardGrocery : BaseEntity
{
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? FarmSourceModule { get; set; }
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = "Received";
    public string? Notes { get; set; }
}

/// <summary>
/// Migrates VarnaiAPI's dbo.DietaryGuidelinesReference.
/// </summary>
public sealed class DietaryGuideline : BaseEntity
{
    public string Topic { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string KeyTakeaways { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
}
