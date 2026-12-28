using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Property;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class PropertyController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAuditLogService _audit;

    public PropertyController(IVarnaiOneDbContext db, IAuditLogService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetProperties(CancellationToken ct)
    {
        var items = await _db.Properties.AsNoTracking()
            .AsSplitQuery()
            .OrderBy(p => p.Name)
            .Select(p => new
            {
                p.Id, p.Name, p.PropertyType, p.Address, p.AreaSqFt, p.SurveyOrPlotNumber,
                p.PurchaseDate, p.PurchasePrice, p.CurrentEstimatedValue, p.OwnershipNotes,
                p.PropertyTaxDueDate, p.AnnualPropertyTax, p.Notes,
                leases = p.Leases.OrderBy(l => l.Status).ThenBy(l => l.TenantName).Select(l => new
                {
                    l.Id, l.TenantName, l.TenantPhone, l.LeaseStartDate, l.LeaseEndDate,
                    l.SecurityDeposit, l.MonthlyRent, l.RentDueDay, l.Status, l.Notes
                }),
                recentTransactions = p.Transactions
                    .OrderByDescending(t => t.TransactionDate)
                    .ThenByDescending(t => t.Id)
                    .Take(12)
                    .Select(t => new
                    {
                        t.Id, t.TransactionType, t.BillingYear, t.BillingMonth, t.Amount, t.TransactionDate, t.DueDate, t.Status, t.Notes
                    })
            })
            .ToListAsync(ct);

        return OkData<object>(new
        {
            totalEstimatedValue = items.Sum(i => i.CurrentEstimatedValue ?? i.PurchasePrice ?? 0m),
            monthlyRentPotential = items.SelectMany(i => i.leases).Where(l => l.Status == LeaseStatus.Active).Sum(l => l.MonthlyRent),
            items
        });
    }

    public sealed record CreatePropertyRequest(
        string Name, PropertyType PropertyType, string Address, decimal? AreaSqFt,
        string? SurveyOrPlotNumber, DateOnly? PurchaseDate, decimal? PurchasePrice,
        decimal? CurrentEstimatedValue, string? OwnershipNotes, DateOnly? PropertyTaxDueDate,
        decimal? AnnualPropertyTax, string? Notes);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateProperty([FromBody] CreatePropertyRequest req, CancellationToken ct)
    {
        var item = new PropertyAsset
        {
            Name = req.Name.Trim(), PropertyType = req.PropertyType, Address = req.Address.Trim(),
            AreaSqFt = req.AreaSqFt, SurveyOrPlotNumber = req.SurveyOrPlotNumber?.Trim(),
            PurchaseDate = req.PurchaseDate, PurchasePrice = req.PurchasePrice,
            CurrentEstimatedValue = req.CurrentEstimatedValue, OwnershipNotes = req.OwnershipNotes?.Trim(),
            PropertyTaxDueDate = req.PropertyTaxDueDate, AnnualPropertyTax = req.AnnualPropertyTax,
            Notes = req.Notes?.Trim()
        };
        _db.Properties.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id, item.Name }, "Property added.");
    }

    public sealed record CreateLeaseRequest(
        string TenantName, string? TenantPhone, string? TenantIdRef,
        DateOnly LeaseStartDate, DateOnly? LeaseEndDate, decimal SecurityDeposit,
        decimal MonthlyRent, int RentDueDay, string? Notes);

    [HttpPost("{propertyId:guid}/leases")]
    public async Task<ActionResult<ApiResponse<object>>> CreateLease(Guid propertyId, [FromBody] CreateLeaseRequest req, CancellationToken ct)
    {
        var exists = await _db.Properties.AnyAsync(p => p.Id == propertyId, ct);
        if (!exists) return NotFoundData<object>();

        var lease = new PropertyLease
        {
            PropertyId = propertyId, TenantName = req.TenantName.Trim(),
            TenantPhone = req.TenantPhone?.Trim(), TenantIdRef = req.TenantIdRef?.Trim(),
            LeaseStartDate = req.LeaseStartDate, LeaseEndDate = req.LeaseEndDate,
            SecurityDeposit = req.SecurityDeposit, MonthlyRent = req.MonthlyRent,
            RentDueDay = Math.Clamp(req.RentDueDay, 1, 28), Status = LeaseStatus.Active, Notes = req.Notes?.Trim()
        };
        _db.PropertyLeases.Add(lease);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { lease.Id }, "Lease created.");
    }

    [HttpPost("{propertyId:guid}/leases/{leaseId:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealLeaseTenantId(Guid propertyId, Guid leaseId, CancellationToken ct)
    {
        var lease = await _db.PropertyLeases.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == leaseId && l.PropertyId == propertyId, ct);
        if (lease is null) return NotFoundData<object>("Lease not found.");
        await _audit.LogAsync(AuditAction.Reveal, "property", nameof(PropertyLease), leaseId.ToString(), cancellationToken: ct);
        return OkData<object>(new { lease.Id, lease.TenantIdRef });
    }

    public sealed record CreateTransactionRequest(
        Guid? LeaseId, PropertyTransactionType TransactionType, int? BillingYear, int? BillingMonth,
        decimal Amount, DateOnly TransactionDate, DateOnly? DueDate, BillStatus Status, string? Notes);

    [HttpPost("{propertyId:guid}/transactions")]
    public async Task<ActionResult<ApiResponse<object>>> CreateTransaction(Guid propertyId, [FromBody] CreateTransactionRequest req, CancellationToken ct)
    {
        var exists = await _db.Properties.AnyAsync(p => p.Id == propertyId, ct);
        if (!exists) return NotFoundData<object>();
        if (!await ExistsInTenantAsync(_db.PropertyLeases, req.LeaseId, ct))
            return BadRequestData<object>("Invalid lease reference.");

        var tx = new PropertyTransaction
        {
            PropertyId = propertyId, LeaseId = req.LeaseId, TransactionType = req.TransactionType,
            BillingYear = req.BillingYear, BillingMonth = req.BillingMonth, Amount = req.Amount,
            TransactionDate = req.TransactionDate, DueDate = req.DueDate, Status = req.Status, Notes = req.Notes?.Trim()
        };
        _db.PropertyTransactions.Add(tx);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { tx.Id }, "Property transaction logged.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProperty(Guid id, [FromBody] CreatePropertyRequest req, CancellationToken ct)
    {
        var item = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (item is null) return NotFoundData<object>("Property not found.");
        item.Name = req.Name.Trim();
        item.PropertyType = req.PropertyType;
        item.Address = req.Address.Trim();
        item.AreaSqFt = req.AreaSqFt;
        item.SurveyOrPlotNumber = req.SurveyOrPlotNumber?.Trim();
        item.PurchaseDate = req.PurchaseDate;
        item.PurchasePrice = req.PurchasePrice;
        item.CurrentEstimatedValue = req.CurrentEstimatedValue;
        item.OwnershipNotes = req.OwnershipNotes?.Trim();
        item.PropertyTaxDueDate = req.PropertyTaxDueDate;
        item.AnnualPropertyTax = req.AnnualPropertyTax;
        item.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Property updated.");
    }

    public sealed record UpdateLeaseRequest(
        string TenantName, string? TenantPhone, string? TenantIdRef,
        DateOnly LeaseStartDate, DateOnly? LeaseEndDate, decimal SecurityDeposit,
        decimal MonthlyRent, int RentDueDay, LeaseStatus Status, string? Notes);

    [HttpPut("{propertyId:guid}/leases/{leaseId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateLease(Guid propertyId, Guid leaseId, [FromBody] UpdateLeaseRequest req, CancellationToken ct)
    {
        var lease = await _db.PropertyLeases.FirstOrDefaultAsync(l => l.Id == leaseId && l.PropertyId == propertyId, ct);
        if (lease is null) return NotFoundData<object>("Lease not found.");

        lease.TenantName = req.TenantName.Trim();
        lease.TenantPhone = req.TenantPhone?.Trim();
        if (req.TenantIdRef is not null) lease.TenantIdRef = req.TenantIdRef.Trim();
        lease.LeaseStartDate = req.LeaseStartDate;
        lease.LeaseEndDate = req.LeaseEndDate;
        lease.SecurityDeposit = req.SecurityDeposit;
        lease.MonthlyRent = req.MonthlyRent;
        lease.RentDueDay = Math.Clamp(req.RentDueDay, 1, 28);
        lease.Status = req.Status;
        lease.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { lease.Id }, "Lease updated.");
    }

    [HttpDelete("{propertyId:guid}/leases/{leaseId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteLease(Guid propertyId, Guid leaseId, CancellationToken ct)
    {
        var lease = await _db.PropertyLeases.FirstOrDefaultAsync(l => l.Id == leaseId && l.PropertyId == propertyId, ct);
        if (lease is null) return NotFoundData<object>("Lease not found.");
        _db.PropertyLeases.Remove(lease);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { leaseId }, "Lease removed.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProperty(Guid id, CancellationToken ct)
    {
        var item = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Properties.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Property archived.");
    }
}
