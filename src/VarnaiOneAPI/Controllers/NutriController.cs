using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Nutri;

namespace VarnaiOneAPI.Controllers;

/// <summary>
/// Refactored Family Nutrition, Weekly Meal Planner &amp; Farm-to-Table Kitchen API
/// migrated into the VarnaiOne database (`nutri` schema), linked directly to `family.Members`.
/// </summary>
[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class NutriController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public NutriController(IVarnaiOneDbContext db) => _db = db;

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<object>>> GetSummary(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalProfiles = await _db.MemberNutritionProfiles.AsNoTracking().CountAsync(p => p.IsActive, ct);
        var meals = await _db.WeeklyMealPlanItems.AsNoTracking().ToListAsync(ct);
        var monthGroceries = await _db.KitchenInwardGroceries.AsNoTracking()
            .Where(g => g.EntryDate >= monthStart)
            .ToListAsync(ct);

        var pairedDays = meals
            .GroupBy(m => m.DayIndex)
            .Where(g => g.Any(x => x.IsCollagenRich) && g.Any(x => x.IsVitaminCRich))
            .OrderBy(g => g.Key)
            .Select(g => g.First().DayOfWeek[..Math.Min(3, g.First().DayOfWeek.Length)])
            .ToList();

        return OkData<object>(new
        {
            totalProfiles,
            totalMealPlanItems = meals.Count,
            activeDayName = now.DayOfWeek.ToString(),
            totalInwardItemsMonth = monthGroceries.Count,
            totalGrocerySpendMonth = monthGroceries.Sum(g => g.EstimatedCost),
            collagenVitCDaysCount = pairedDays.Count,
            collagenVitCDayNames = string.Join(", ", pairedDays),
            collagenMealsCount = meals.Count(m => m.IsCollagenRich),
            vitaminCMealsCount = meals.Count(m => m.IsVitaminCRich)
        });
    }

    [HttpGet("profiles")]
    public async Task<ActionResult<ApiResponse<object>>> GetProfiles(CancellationToken ct)
    {
        var items = await _db.MemberNutritionProfiles.AsNoTracking()
            .Include(p => p.Member)
            .OrderBy(p => p.Member.Name)
            .Select(p => new
            {
                p.Id, p.MemberId, memberName = p.Member.Name, relationshipRole = p.Member.Relationship.ToString(),
                p.DailyActivityLevel, p.CookedRicePortion, p.MilletDosaCount,
                p.CookedChickenGrams, p.CookedFishGrams, p.CookedMuttonGrams, p.CurdGrams,
                p.DailyCalorieTarget, p.DailyProteinTargetGrams, p.DailyWaterTargetLiters,
                p.DietaryNotes, p.IsCalorieRestricted, p.IsActive
            })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveNutritionProfileRequest(
        Guid MemberId, string DailyActivityLevel, string CookedRicePortion, string MilletDosaCount,
        int CookedChickenGrams, int CookedFishGrams, int CookedMuttonGrams, int CurdGrams,
        int? DailyCalorieTarget, int? DailyProteinTargetGrams, decimal? DailyWaterTargetLiters,
        string? DietaryNotes, bool IsCalorieRestricted);

    [HttpPost("profiles")]
    public async Task<ActionResult<ApiResponse<object>>> SaveProfile([FromBody] SaveNutritionProfileRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var profile = await _db.MemberNutritionProfiles.FirstOrDefaultAsync(p => p.MemberId == req.MemberId, ct);
        if (profile is null)
        {
            profile = new MemberNutritionProfile { MemberId = req.MemberId, IsActive = true };
            _db.MemberNutritionProfiles.Add(profile);
        }

        profile.DailyActivityLevel = req.DailyActivityLevel.Trim();
        profile.CookedRicePortion = req.CookedRicePortion.Trim();
        profile.MilletDosaCount = req.MilletDosaCount.Trim();
        profile.CookedChickenGrams = req.CookedChickenGrams;
        profile.CookedFishGrams = req.CookedFishGrams;
        profile.CookedMuttonGrams = req.CookedMuttonGrams;
        profile.CurdGrams = req.CurdGrams;
        profile.DailyCalorieTarget = req.DailyCalorieTarget;
        profile.DailyProteinTargetGrams = req.DailyProteinTargetGrams;
        profile.DailyWaterTargetLiters = req.DailyWaterTargetLiters;
        profile.DietaryNotes = req.DietaryNotes?.Trim();
        profile.IsCalorieRestricted = req.IsCalorieRestricted;

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { profile.Id }, "Nutrition profile saved.");
    }

    [HttpDelete("profiles/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProfile(Guid id, CancellationToken ct)
    {
        var item = await _db.MemberNutritionProfiles.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.MemberNutritionProfiles.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Nutrition profile archived.");
    }

    [HttpGet("weekly-plan")]
    public async Task<ActionResult<ApiResponse<object>>> GetWeeklyPlan([FromQuery] string? dayOfWeek, CancellationToken ct)
    {
        var query = _db.WeeklyMealPlanItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(dayOfWeek) && !dayOfWeek.Equals("All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(m => m.DayOfWeek == dayOfWeek);

        var items = await query.OrderBy(m => m.DayIndex).ThenBy(m => m.MealOrder).ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveMealPlanRequest(
        Guid? Id, string DayOfWeek, int DayIndex, string MealType, int MealOrder, string TimeWindow,
        string MenuTitle, string? DetailedDescription, string? PrimaryGrainOrMillet, string? KeeraiOrVegType,
        string? ProteinSource, bool IsVegetarian, string? PrepInstructions,
        bool IsCollagenRich, bool IsVitaminCRich, string? CollagenVitCTag);

    [HttpPost("weekly-plan")]
    public async Task<ActionResult<ApiResponse<object>>> SaveMealPlanItem([FromBody] SaveMealPlanRequest req, CancellationToken ct)
    {
        WeeklyMealPlanItem? item = null;
        if (req.Id.HasValue && req.Id.Value != Guid.Empty)
            item = await _db.WeeklyMealPlanItems.FirstOrDefaultAsync(m => m.Id == req.Id.Value, ct);

        if (item is null)
        {
            item = new WeeklyMealPlanItem();
            _db.WeeklyMealPlanItems.Add(item);
        }

        item.DayOfWeek = req.DayOfWeek.Trim();
        item.DayIndex = req.DayIndex;
        item.MealType = req.MealType.Trim();
        item.MealOrder = req.MealOrder;
        item.TimeWindow = req.TimeWindow.Trim();
        item.MenuTitle = req.MenuTitle.Trim();
        item.DetailedDescription = req.DetailedDescription?.Trim();
        item.PrimaryGrainOrMillet = req.PrimaryGrainOrMillet?.Trim();
        item.KeeraiOrVegType = req.KeeraiOrVegType?.Trim();
        item.ProteinSource = req.ProteinSource?.Trim();
        item.IsVegetarian = req.IsVegetarian;
        item.PrepInstructions = req.PrepInstructions?.Trim();
        item.IsCollagenRich = req.IsCollagenRich;
        item.IsVitaminCRich = req.IsVitaminCRich;
        item.CollagenVitCTag = req.CollagenVitCTag?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Meal plan item saved.");
    }

    [HttpDelete("weekly-plan/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteWeeklyPlanItem(Guid id, CancellationToken ct)
    {
        var item = await _db.WeeklyMealPlanItems.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.WeeklyMealPlanItems.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Meal plan item archived.");
    }

    [HttpGet("daily-logs")]
    public async Task<ActionResult<ApiResponse<object>>> GetDailyLogs([FromQuery] Guid? memberId, [FromQuery] DateOnly? date, CancellationToken ct)
    {
        var query = _db.DailyNutritionLogs.AsNoTracking().Include(l => l.Member).AsQueryable();
        if (memberId.HasValue) query = query.Where(l => l.MemberId == memberId.Value);
        if (date.HasValue) query = query.Where(l => l.LogDate == date.Value);

        var items = await query.OrderByDescending(l => l.LogDate).ThenByDescending(l => l.CreatedAt)
            .Select(l => new
            {
                l.Id, l.MemberId, memberName = l.Member.Name, l.LogDate, l.MealType,
                l.FoodDescription, l.Calories, l.ProteinGrams, l.CarbsGrams, l.FatGrams,
                l.FiberGrams, l.WaterMl, l.WasFollowedPlan, l.Notes
            })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record CreateDailyLogRequest(
        Guid MemberId, DateOnly LogDate, string MealType, Guid? MealPlanItemId, string FoodDescription,
        int? Calories, decimal? ProteinGrams, decimal? CarbsGrams, decimal? FatGrams, decimal? FiberGrams,
        int? WaterMl, bool WasFollowedPlan, string? Notes);

    [HttpPost("daily-logs")]
    public async Task<ActionResult<ApiResponse<object>>> CreateDailyLog([FromBody] CreateDailyLogRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.MemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        if (!await ExistsInTenantAsync(_db.WeeklyMealPlanItems, req.MealPlanItemId, ct))
            return BadRequestData<object>("Invalid meal plan item reference.");
        var log = new DailyNutritionLog
        {
            MemberId = req.MemberId, LogDate = req.LogDate, MealType = req.MealType.Trim(),
            MealPlanItemId = req.MealPlanItemId, FoodDescription = req.FoodDescription.Trim(),
            Calories = req.Calories, ProteinGrams = req.ProteinGrams, CarbsGrams = req.CarbsGrams,
            FatGrams = req.FatGrams, FiberGrams = req.FiberGrams, WaterMl = req.WaterMl,
            WasFollowedPlan = req.WasFollowedPlan, Notes = req.Notes?.Trim()
        };
        _db.DailyNutritionLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { log.Id }, "Daily nutrition log saved.");
    }

    [HttpDelete("daily-logs/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteDailyLog(Guid id, CancellationToken ct)
    {
        var item = await _db.DailyNutritionLogs.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.DailyNutritionLogs.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Daily nutrition log archived.");
    }

    [HttpGet("grocery")]
    public async Task<ActionResult<ApiResponse<object>>> GetGrocery([FromQuery] string? status, [FromQuery] string? category, CancellationToken ct)
    {
        var query = _db.KitchenInwardGroceries.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(g => g.Status == status);
        if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(g => g.Category == category);

        var items = await query.OrderByDescending(g => g.EntryDate).ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveGroceryRequest(
        Guid? Id, DateTime EntryDate, string ItemName, string Category, decimal Quantity,
        string Unit, string? FarmSourceModule, decimal EstimatedCost, string Status, string? Notes);

    [HttpPost("grocery")]
    public async Task<ActionResult<ApiResponse<object>>> SaveGrocery([FromBody] SaveGroceryRequest req, CancellationToken ct)
    {
        KitchenInwardGrocery? item = null;
        if (req.Id.HasValue && req.Id.Value != Guid.Empty)
            item = await _db.KitchenInwardGroceries.FirstOrDefaultAsync(g => g.Id == req.Id.Value, ct);
        if (item is null)
        {
            item = new KitchenInwardGrocery();
            _db.KitchenInwardGroceries.Add(item);
        }

        item.EntryDate = req.EntryDate;
        item.ItemName = req.ItemName.Trim();
        item.Category = req.Category.Trim();
        item.Quantity = req.Quantity;
        item.Unit = req.Unit.Trim();
        item.FarmSourceModule = req.FarmSourceModule?.Trim();
        item.EstimatedCost = req.EstimatedCost;
        item.Status = req.Status.Trim();
        item.Notes = req.Notes?.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Grocery inward saved.");
    }

    [HttpDelete("grocery/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteGrocery(Guid id, CancellationToken ct)
    {
        var item = await _db.KitchenInwardGroceries.FirstOrDefaultAsync(g => g.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.KitchenInwardGroceries.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Grocery item removed.");
    }

    [HttpGet("guidelines")]
    public async Task<ActionResult<ApiResponse<object>>> GetGuidelines(CancellationToken ct)
    {
        var items = await _db.DietaryGuidelines.AsNoTracking().OrderBy(g => g.DisplayOrder).ToListAsync(ct);
        return OkData<object>(items);
    }

    [HttpGet("portion-calculation")]
    public async Task<ActionResult<ApiResponse<object>>> CalculatePortions([FromQuery] string dishType = "Mutton", CancellationToken ct = default)
    {
        var profiles = await _db.MemberNutritionProfiles.AsNoTracking()
            .Include(p => p.Member)
            .Where(p => p.IsActive)
            .ToListAsync(ct);

        var dish = dishType.Trim().ToLowerInvariant();
        var yieldPct = dish switch
        {
            "chicken" => 0.72m,
            "fish" => 0.78m,
            _ => 0.65m
        };

        var memberPortions = profiles.Select(p =>
        {
            var cooked = dish switch
            {
                "chicken" => p.CookedChickenGrams,
                "fish" => p.CookedFishGrams,
                _ => p.CookedMuttonGrams
            };
            return new { memberName = p.Member.Name, relationshipRole = p.Member.Relationship.ToString(), cookedPortionGrams = cooked, p.CookedRicePortion, p.CurdGrams };
        }).ToList();

        var totalCooked = memberPortions.Sum(x => x.cookedPortionGrams);
        var rawRecommended = yieldPct > 0 ? Math.Round(totalCooked / yieldPct, 0) : totalCooked;

        return OkData<object>(new
        {
            meatOrDishType = dishType,
            totalCookedTargetGrams = totalCooked,
            yieldPercentage = yieldPct * 100m,
            recommendedRawPurchaseGrams = rawRecommended,
            purchasePrompt = $"Buy approx. {rawRecommended:N0}g raw {dishType} for {totalCooked:N0}g cooked family portions.",
            memberPortions
        });
    }
}
