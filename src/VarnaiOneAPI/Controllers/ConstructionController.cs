using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Property;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/construction")]
[Route("api/v1/construction")]
public sealed class ConstructionController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public ConstructionController(IVarnaiOneDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetProjects(
        [FromQuery] BuildingProjectStatus? status,
        [FromQuery] BuildingProjectType? projectType,
        CancellationToken ct)
    {
        var query = _db.ConstructionProjects.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);
        if (projectType.HasValue)
            query = query.Where(p => p.ProjectType == projectType.Value);

        // SQL-side aggregate projection: avoids materializing hundreds/thousands of expense rows just to sum/count.
        var rows = await query
            .OrderBy(p => p.Status == BuildingProjectStatus.Completed ? 1 : 0)
            .ThenByDescending(p => p.StartDate)
            .Select(p => new
            {
                p.Id,
                p.PropertyId,
                propertyName = p.Property != null ? p.Property.Name : null,
                p.ProjectName,
                p.ProjectType,
                p.Location,
                p.ContractorName,
                p.ContractorPhone,
                p.EngineerOrArchitect,
                p.AreaSqFt,
                p.BudgetAmount,
                p.StartDate,
                p.TargetEndDate,
                p.CompletedDate,
                p.Status,
                p.Notes,
                expenseCount = p.Expenses.Count(),
                totalSpent = p.Expenses.Sum(e => (decimal?)e.Amount) ?? 0m,
                totalPaid = p.Expenses.Sum(e => (decimal?)(e.IsPaid ? (e.PaidAmount > 0 ? e.PaidAmount : e.Amount) : e.PaidAmount)) ?? 0m
            })
            .ToListAsync(ct);

        var items = rows.Select(p =>
        {
            var totalPending = Math.Max(0m, p.totalSpent - p.totalPaid);
            var budgetRemaining = p.BudgetAmount - p.totalSpent;
            var budgetUsedPct = p.BudgetAmount > 0 ? Math.Round((p.totalSpent / p.BudgetAmount) * 100m, 1) : 0m;
            var costPerSqFt = p.AreaSqFt is > 0 ? Math.Round(p.totalSpent / p.AreaSqFt.Value, 2) : (decimal?)null;

            return new
            {
                p.Id,
                p.PropertyId,
                p.propertyName,
                p.ProjectName,
                p.ProjectType,
                p.Location,
                p.ContractorName,
                p.ContractorPhone,
                p.EngineerOrArchitect,
                p.AreaSqFt,
                p.BudgetAmount,
                p.StartDate,
                p.TargetEndDate,
                p.CompletedDate,
                p.Status,
                p.Notes,
                p.expenseCount,
                p.totalSpent,
                p.totalPaid,
                totalPending,
                budgetRemaining,
                budgetUsedPercent = budgetUsedPct,
                costPerSqFt
            };
        }).ToList();

        return OkData<object>(new
        {
            totalBudget = items.Sum(i => i.BudgetAmount),
            totalSpent = items.Sum(i => i.totalSpent),
            totalPaid = items.Sum(i => i.totalPaid),
            totalPending = items.Sum(i => i.totalPending),
            activeCount = items.Count(i => i.Status == BuildingProjectStatus.InProgress),
            projectCount = items.Count,
            items
        });
    }

    public sealed record SaveProjectRequest(
        Guid? PropertyId,
        string ProjectName,
        BuildingProjectType ProjectType,
        string? Location,
        string? ContractorName,
        string? ContractorPhone,
        string? EngineerOrArchitect,
        decimal? AreaSqFt,
        decimal BudgetAmount,
        DateOnly StartDate,
        DateOnly? TargetEndDate,
        DateOnly? CompletedDate,
        BuildingProjectStatus Status = BuildingProjectStatus.InProgress,
        string? Notes = null);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateProject(
        [FromBody] SaveProjectRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ProjectName))
            return BadRequestData<object>("Project name is required.");
        if (!await ExistsInTenantAsync(_db.Properties, req.PropertyId, ct))
            return BadRequestData<object>("Invalid property reference.");

        var project = new ConstructionProject
        {
            PropertyId = req.PropertyId,
            ProjectName = req.ProjectName.Trim(),
            ProjectType = req.ProjectType,
            Location = req.Location?.Trim(),
            ContractorName = req.ContractorName?.Trim(),
            ContractorPhone = req.ContractorPhone?.Trim(),
            EngineerOrArchitect = req.EngineerOrArchitect?.Trim(),
            AreaSqFt = req.AreaSqFt,
            BudgetAmount = Math.Max(0m, req.BudgetAmount),
            StartDate = req.StartDate,
            TargetEndDate = req.TargetEndDate,
            CompletedDate = req.CompletedDate,
            Status = req.Status,
            Notes = req.Notes?.Trim()
        };

        _db.ConstructionProjects.Add(project);
        await _db.SaveChangesAsync(ct);

        return CreatedData<object>(new { project.Id, project.ProjectName }, "Construction project created.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProject(
        Guid id,
        [FromBody] SaveProjectRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.ProjectName))
            return BadRequestData<object>("Project name is required.");
        if (!await ExistsInTenantAsync(_db.Properties, req.PropertyId, ct))
            return BadRequestData<object>("Invalid property reference.");

        var project = await _db.ConstructionProjects.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (project is null) return NotFoundData<object>("Construction project not found.");

        project.PropertyId = req.PropertyId;
        project.ProjectName = req.ProjectName.Trim();
        project.ProjectType = req.ProjectType;
        project.Location = req.Location?.Trim();
        project.ContractorName = req.ContractorName?.Trim();
        project.ContractorPhone = req.ContractorPhone?.Trim();
        project.EngineerOrArchitect = req.EngineerOrArchitect?.Trim();
        project.AreaSqFt = req.AreaSqFt;
        project.BudgetAmount = Math.Max(0m, req.BudgetAmount);
        project.StartDate = req.StartDate;
        project.TargetEndDate = req.TargetEndDate;
        project.CompletedDate = req.CompletedDate;
        project.Status = req.Status;
        if (req.Notes is not null) project.Notes = req.Notes.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { project.Id }, "Construction project updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProject(Guid id, CancellationToken ct)
    {
        var project = await _db.ConstructionProjects.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (project is null) return NotFoundData<object>("Construction project not found.");

        _db.ConstructionProjects.Remove(project);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Construction project archived.");
    }

    [HttpGet("{projectId:guid}/expenses")]
    public async Task<ActionResult<ApiResponse<object>>> GetProjectExpenses(
        Guid projectId,
        [FromQuery] string? category,
        [FromQuery] string? stage,
        [FromQuery] string? paidBy,
        [FromQuery] string? search,
        CancellationToken ct)
    {
        var project = await _db.ConstructionProjects.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == projectId, ct);
        if (project is null) return NotFoundData<object>("Construction project not found.");

        var allExpenses = await _db.ConstructionExpenses.AsNoTracking()
            .Where(e => e.ProjectId == projectId)
            .OrderByDescending(e => e.ExpenseDate)
            .ThenByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

        var filtered = allExpenses.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(category))
            filtered = filtered.Where(e => string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(stage))
            filtered = filtered.Where(e => string.Equals(e.Stage, stage, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(paidBy))
            filtered = filtered.Where(e => string.Equals(e.PaidBy, paidBy, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            filtered = filtered.Where(e =>
                e.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (e.VendorOrWorker?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Category.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (e.BillNumber?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.Notes?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var filteredList = filtered.ToList();
        var totalSpentAll = allExpenses.Sum(e => e.Amount);
        var totalPaidAll = allExpenses.Sum(e => e.IsPaid ? (e.PaidAmount > 0 ? e.PaidAmount : e.Amount) : e.PaidAmount);
        var totalPendingAll = Math.Max(0m, totalSpentAll - totalPaidAll);

        var categoryBreakdown = allExpenses
            .GroupBy(e => e.Category)
            .Select(g => new { category = g.Key, amount = g.Sum(x => x.Amount), count = g.Count() })
            .OrderByDescending(x => x.amount)
            .ToList();

        var paidByBreakdown = allExpenses
            .Where(e => !string.IsNullOrWhiteSpace(e.PaidBy))
            .GroupBy(e => e.PaidBy!.Trim())
            .Select(g => new { paidBy = g.Key, amount = g.Sum(x => x.Amount), count = g.Count() })
            .OrderByDescending(x => x.amount)
            .ToList();

        var stageBreakdown = allExpenses
            .Where(e => !string.IsNullOrWhiteSpace(e.Stage))
            .GroupBy(e => e.Stage!.Trim())
            .Select(g => new { stage = g.Key, amount = g.Sum(x => x.Amount), count = g.Count() })
            .OrderByDescending(x => x.amount)
            .ToList();

        return OkData<object>(new
        {
            projectId = project.Id,
            project.ProjectName,
            project.BudgetAmount,
            project.AreaSqFt,
            totalSpent = totalSpentAll,
            totalPaid = totalPaidAll,
            totalPending = totalPendingAll,
            budgetRemaining = project.BudgetAmount - totalSpentAll,
            budgetUsedPercent = project.BudgetAmount > 0 ? Math.Round((totalSpentAll / project.BudgetAmount) * 100m, 1) : 0m,
            costPerSqFt = project.AreaSqFt is > 0 ? Math.Round(totalSpentAll / project.AreaSqFt.Value, 2) : (decimal?)null,
            categoryBreakdown,
            paidByBreakdown,
            stageBreakdown,
            items = filteredList.Select(e => new
            {
                e.Id,
                e.ProjectId,
                e.ExpenseDate,
                e.Category,
                e.Stage,
                e.Description,
                e.VendorOrWorker,
                e.Quantity,
                e.Unit,
                e.UnitRate,
                e.Amount,
                e.PaidAmount,
                pendingAmount = Math.Max(0m, e.Amount - (e.IsPaid ? (e.PaidAmount > 0 ? e.PaidAmount : e.Amount) : e.PaidAmount)),
                e.PaymentMode,
                e.PaidBy,
                e.BillNumber,
                e.IsPaid,
                e.Notes
            })
        });
    }

    public sealed record SaveExpenseRequest(
        DateOnly ExpenseDate,
        string Category,
        string? Stage,
        string Description,
        string? VendorOrWorker,
        decimal? Quantity,
        string? Unit,
        decimal? UnitRate,
        decimal Amount,
        decimal? PaidAmount,
        string? PaymentMode,
        string? PaidBy,
        string? BillNumber,
        bool IsPaid = true,
        string? Notes = null);

    [HttpPost("{projectId:guid}/expenses")]
    public async Task<ActionResult<ApiResponse<object>>> CreateExpense(
        Guid projectId,
        [FromBody] SaveExpenseRequest req,
        CancellationToken ct)
    {
        var projectExists = await _db.ConstructionProjects.AnyAsync(p => p.Id == projectId, ct);
        if (!projectExists) return NotFoundData<object>("Construction project not found.");
        if (string.IsNullOrWhiteSpace(req.Description) || req.Amount <= 0m)
            return BadRequestData<object>("Description and amount (> 0) are required.");

        var amount = Math.Round(req.Amount, 2);
        var paid = req.IsPaid
            ? (req.PaidAmount is > 0 ? Math.Min(amount, Math.Round(req.PaidAmount.Value, 2)) : amount)
            : Math.Clamp(req.PaidAmount ?? 0m, 0m, amount);

        var expense = new ConstructionExpense
        {
            ProjectId = projectId,
            ExpenseDate = req.ExpenseDate,
            Category = string.IsNullOrWhiteSpace(req.Category) ? "Materials" : req.Category.Trim(),
            Stage = req.Stage?.Trim(),
            Description = req.Description.Trim(),
            VendorOrWorker = req.VendorOrWorker?.Trim(),
            Quantity = req.Quantity,
            Unit = req.Unit?.Trim(),
            UnitRate = req.UnitRate,
            Amount = amount,
            PaidAmount = paid,
            PaymentMode = req.PaymentMode?.Trim(),
            PaidBy = req.PaidBy?.Trim(),
            BillNumber = req.BillNumber?.Trim(),
            IsPaid = paid >= amount,
            Notes = req.Notes?.Trim()
        };

        _db.ConstructionExpenses.Add(expense);
        await _db.SaveChangesAsync(ct);

        return CreatedData<object>(new { expense.Id, expense.Amount, expense.IsPaid }, "Construction expense added.");
    }

    [HttpPut("expenses/{expenseId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateExpense(
        Guid expenseId,
        [FromBody] SaveExpenseRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Description) || req.Amount <= 0m)
            return BadRequestData<object>("Description and amount (> 0) are required.");

        var expense = await _db.ConstructionExpenses.FirstOrDefaultAsync(e => e.Id == expenseId, ct);
        if (expense is null) return NotFoundData<object>("Construction expense not found.");

        var amount = Math.Round(req.Amount, 2);
        var paid = req.IsPaid
            ? (req.PaidAmount is > 0 ? Math.Min(amount, Math.Round(req.PaidAmount.Value, 2)) : amount)
            : Math.Clamp(req.PaidAmount ?? 0m, 0m, amount);

        expense.ExpenseDate = req.ExpenseDate;
        expense.Category = string.IsNullOrWhiteSpace(req.Category) ? "Materials" : req.Category.Trim();
        expense.Stage = req.Stage?.Trim();
        expense.Description = req.Description.Trim();
        expense.VendorOrWorker = req.VendorOrWorker?.Trim();
        expense.Quantity = req.Quantity;
        expense.Unit = req.Unit?.Trim();
        expense.UnitRate = req.UnitRate;
        expense.Amount = amount;
        expense.PaidAmount = paid;
        expense.PaymentMode = req.PaymentMode?.Trim();
        expense.PaidBy = req.PaidBy?.Trim();
        expense.BillNumber = req.BillNumber?.Trim();
        expense.IsPaid = paid >= amount;
        if (req.Notes is not null) expense.Notes = req.Notes.Trim();

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { expense.Id, expense.Amount, expense.IsPaid }, "Construction expense updated.");
    }

    [HttpPost("expenses/{expenseId:guid}/toggle-paid")]
    public async Task<ActionResult<ApiResponse<object>>> ToggleExpensePaid(Guid expenseId, CancellationToken ct)
    {
        var expense = await _db.ConstructionExpenses.FirstOrDefaultAsync(e => e.Id == expenseId, ct);
        if (expense is null) return NotFoundData<object>("Construction expense not found.");

        if (expense.IsPaid)
        {
            expense.IsPaid = false;
            expense.PaidAmount = 0m;
        }
        else
        {
            expense.IsPaid = true;
            expense.PaidAmount = expense.Amount;
        }

        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { expense.Id, expense.IsPaid, expense.PaidAmount }, "Expense payment status updated.");
    }

    [HttpDelete("expenses/{expenseId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteExpense(Guid expenseId, CancellationToken ct)
    {
        var expense = await _db.ConstructionExpenses.FirstOrDefaultAsync(e => e.Id == expenseId, ct);
        if (expense is null) return NotFoundData<object>("Construction expense not found.");

        _db.ConstructionExpenses.Remove(expense);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { expenseId }, "Construction expense removed.");
    }
}
