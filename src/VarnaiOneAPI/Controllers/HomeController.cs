using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Home;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class HomeController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public HomeController(IVarnaiOneDbContext db) => _db = db;

    // ─── Appliances ────────────────────────────────────────────────────────────
    [HttpGet("appliances")]
    public async Task<ActionResult<ApiResponse<object>>> GetAppliances(CancellationToken ct)
    {
        var items = await _db.Appliances.AsNoTracking()
            .Include(a => a.ServiceProvider)
            .Include(a => a.ServiceLogs.OrderByDescending(l => l.ServiceDate))
            .Select(a => new
            {
                a.Id, a.Name, a.Category, a.Brand, a.ModelNumber, a.SerialNumber, a.RoomLocation,
                a.PurchaseDate, a.PurchasePrice, a.WarrantyExpiryDate, a.LastServiceDate,
                a.NextElectricalServiceDate, a.ServiceProviderId,
                providerName = a.ServiceProvider != null ? a.ServiceProvider.Name : null,
                a.Notes,
                totalRepairCost = a.ServiceLogs.Sum(l => l.Cost),
                serviceLogs = a.ServiceLogs.Select(l => new { l.Id, l.ServiceDate, l.Description, l.Cost, l.NextServiceDate })
            })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveApplianceRequest(
        string Name, ApplianceCategory Category, string? Brand, string? ModelNumber, string? SerialNumber,
        string? RoomLocation, DateOnly? PurchaseDate, decimal? PurchasePrice, DateOnly? WarrantyExpiryDate,
        DateOnly? NextElectricalServiceDate, Guid? ServiceProviderId, string? InvoiceUrl, string? Notes);

    [HttpPost("appliances")]
    public async Task<ActionResult<ApiResponse<object>>> CreateAppliance([FromBody] SaveApplianceRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.ServiceProviderId, ct))
            return BadRequestData<object>("Invalid service provider reference.");
        var item = new Appliance
        {
            Name = req.Name.Trim(), Category = req.Category, Brand = req.Brand?.Trim(),
            ModelNumber = req.ModelNumber?.Trim(), SerialNumber = req.SerialNumber?.Trim(),
            RoomLocation = req.RoomLocation?.Trim(), PurchaseDate = req.PurchaseDate,
            PurchasePrice = req.PurchasePrice, WarrantyExpiryDate = req.WarrantyExpiryDate,
            NextElectricalServiceDate = req.NextElectricalServiceDate,
            ServiceProviderId = req.ServiceProviderId, InvoiceUrl = req.InvoiceUrl?.Trim(), Notes = req.Notes?.Trim()
        };
        _db.Appliances.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id, item.Name }, "Appliance added.");
    }

    [HttpPut("appliances/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateAppliance(Guid id, [FromBody] SaveApplianceRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.ServiceProviderId, ct))
            return BadRequestData<object>("Invalid service provider reference.");
        var item = await _db.Appliances.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (item is null) return NotFoundData<object>("Appliance not found.");
        item.Name = req.Name.Trim();
        item.Category = req.Category;
        item.Brand = req.Brand?.Trim();
        item.ModelNumber = req.ModelNumber?.Trim();
        item.SerialNumber = req.SerialNumber?.Trim();
        item.RoomLocation = req.RoomLocation?.Trim();
        item.PurchaseDate = req.PurchaseDate;
        item.PurchasePrice = req.PurchasePrice;
        item.WarrantyExpiryDate = req.WarrantyExpiryDate;
        item.NextElectricalServiceDate = req.NextElectricalServiceDate;
        item.ServiceProviderId = req.ServiceProviderId;
        item.InvoiceUrl = req.InvoiceUrl?.Trim();
        item.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Appliance updated.");
    }

    [HttpDelete("appliances/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteAppliance(Guid id, CancellationToken ct)
    {
        var item = await _db.Appliances.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.Appliances.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Appliance archived.");
    }

    public sealed record AddApplianceServiceRequest(DateOnly ServiceDate, string Description, decimal Cost, Guid? ServiceProviderId, DateOnly? NextServiceDate, string? Notes);

    [HttpPost("appliances/{applianceId:guid}/service")]
    public async Task<ActionResult<ApiResponse<object>>> AddApplianceService(Guid applianceId, [FromBody] AddApplianceServiceRequest req, CancellationToken ct)
    {
        var appliance = await _db.Appliances.FirstOrDefaultAsync(a => a.Id == applianceId, ct);
        if (appliance is null) return NotFoundData<object>();
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.ServiceProviderId, ct))
            return BadRequestData<object>("Invalid service provider reference.");

        var log = new ApplianceServiceLog
        {
            ApplianceId = applianceId, ServiceDate = req.ServiceDate, Description = req.Description.Trim(),
            Cost = req.Cost, ServiceProviderId = req.ServiceProviderId, NextServiceDate = req.NextServiceDate, Notes = req.Notes?.Trim()
        };
        appliance.LastServiceDate = req.ServiceDate;
        if (req.NextServiceDate.HasValue) appliance.NextElectricalServiceDate = req.NextServiceDate;
        _db.ApplianceServiceLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { log.Id }, "Service log added.");
    }

    // ─── Electricity Bills ─────────────────────────────────────────────────────
    [HttpGet("electricity")]
    public async Task<ActionResult<ApiResponse<object>>> GetElectricityBills(CancellationToken ct)
    {
        var items = await _db.ElectricityBills.AsNoTracking()
            .OrderByDescending(e => e.BillingYear).ThenByDescending(e => e.BillingMonth)
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveElectricityRequest(
        int BillingYear, int BillingMonth, string? ConsumerNumber, decimal UnitsConsumed,
        decimal BillAmount, decimal ElectricalMaintenanceCost, DateOnly? DueDate, DateOnly? PaidDate,
        BillStatus Status, string? Notes);

    [HttpPost("electricity")]
    public async Task<ActionResult<ApiResponse<object>>> CreateElectricityBill([FromBody] SaveElectricityRequest req, CancellationToken ct)
    {
        var bill = new ElectricityBill
        {
            BillingYear = req.BillingYear, BillingMonth = req.BillingMonth, ConsumerNumber = req.ConsumerNumber?.Trim(),
            UnitsConsumed = req.UnitsConsumed, BillAmount = req.BillAmount,
            ElectricalMaintenanceCost = req.ElectricalMaintenanceCost, DueDate = req.DueDate,
            PaidDate = req.PaidDate, Status = req.Status, Notes = req.Notes?.Trim()
        };
        _db.ElectricityBills.Add(bill);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { bill.Id }, "Electricity bill logged.");
    }

    [HttpPut("electricity/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateElectricityBill(Guid id, [FromBody] SaveElectricityRequest req, CancellationToken ct)
    {
        var bill = await _db.ElectricityBills.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (bill is null) return NotFoundData<object>("Electricity bill not found.");
        bill.BillingYear = req.BillingYear;
        bill.BillingMonth = req.BillingMonth;
        bill.ConsumerNumber = req.ConsumerNumber?.Trim();
        bill.UnitsConsumed = req.UnitsConsumed;
        bill.BillAmount = req.BillAmount;
        bill.ElectricalMaintenanceCost = req.ElectricalMaintenanceCost;
        bill.DueDate = req.DueDate;
        bill.PaidDate = req.PaidDate;
        bill.Status = req.Status;
        bill.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { bill.Id }, "Electricity bill updated.");
    }

    [HttpDelete("electricity/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteElectricityBill(Guid id, CancellationToken ct)
    {
        var bill = await _db.ElectricityBills.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (bill is null) return NotFoundData<object>();
        _db.ElectricityBills.Remove(bill);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Electricity bill archived.");
    }

    // ─── Solar Logs & Monthly Generation Chart ─────────────────────────────────
    [HttpGet("solar")]
    public async Task<ActionResult<ApiResponse<object>>> GetSolarLogs(CancellationToken ct)
    {
        var items = await _db.SolarLogs.AsNoTracking()
            .Include(s => s.TechnicianContact)
            .OrderByDescending(s => s.LogDate)
            .Select(s => new
            {
                s.Id, s.LogDate, s.LogType, s.UnitsGeneratedKwh, s.UnitsExportedKwh,
                s.InverterStatus, s.MaintenanceCost, s.TechnicianContactId,
                technicianName = s.TechnicianContact != null ? s.TechnicianContact.Name : null,
                s.NextServiceDate, s.Notes
            })
            .ToListAsync(ct);

        var monthlyGeneration = items
            .Where(i => i.UnitsGeneratedKwh.HasValue || i.UnitsExportedKwh.HasValue)
            .GroupBy(i => new { i.LogDate.Year, i.LogDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new
            {
                month = new DateOnly(g.Key.Year, g.Key.Month, 1).ToString("MMM yy"),
                generatedKwh = g.Sum(x => x.UnitsGeneratedKwh ?? 0m),
                exportedKwh = g.Sum(x => x.UnitsExportedKwh ?? 0m)
            })
            .ToList();

        return OkData<object>(new
        {
            totalGeneratedKwh = items.Sum(i => i.UnitsGeneratedKwh ?? 0m),
            totalExportedKwh = items.Sum(i => i.UnitsExportedKwh ?? 0m),
            totalMaintenanceCost = items.Sum(i => i.MaintenanceCost),
            monthlyGeneration,
            items
        });
    }

    public sealed record SaveSolarRequest(
        DateOnly LogDate, SolarLogType LogType, decimal? UnitsGeneratedKwh, decimal? UnitsExportedKwh,
        string? InverterStatus, decimal MaintenanceCost, Guid? TechnicianContactId,
        DateOnly? NextServiceDate, string? Notes);

    [HttpPost("solar")]
    public async Task<ActionResult<ApiResponse<object>>> CreateSolarLog([FromBody] SaveSolarRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.TechnicianContactId, ct))
            return BadRequestData<object>("Invalid technician contact reference.");
        var log = new SolarLog
        {
            LogDate = req.LogDate, LogType = req.LogType,
            UnitsGeneratedKwh = req.UnitsGeneratedKwh, UnitsExportedKwh = req.UnitsExportedKwh,
            InverterStatus = req.InverterStatus?.Trim(), MaintenanceCost = req.MaintenanceCost,
            TechnicianContactId = req.TechnicianContactId, NextServiceDate = req.NextServiceDate,
            Notes = req.Notes?.Trim()
        };
        _db.SolarLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { log.Id }, "Solar log recorded.");
    }

    [HttpPut("solar/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSolarLog(Guid id, [FromBody] SaveSolarRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.TechnicianContactId, ct))
            return BadRequestData<object>("Invalid technician contact reference.");
        var log = await _db.SolarLogs.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (log is null) return NotFoundData<object>("Solar log not found.");
        log.LogDate = req.LogDate;
        log.LogType = req.LogType;
        log.UnitsGeneratedKwh = req.UnitsGeneratedKwh;
        log.UnitsExportedKwh = req.UnitsExportedKwh;
        log.InverterStatus = req.InverterStatus?.Trim();
        log.MaintenanceCost = req.MaintenanceCost;
        log.TechnicianContactId = req.TechnicianContactId;
        log.NextServiceDate = req.NextServiceDate;
        log.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { log.Id }, "Solar log updated.");
    }

    [HttpDelete("solar/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSolarLog(Guid id, CancellationToken ct)
    {
        var log = await _db.SolarLogs.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (log is null) return NotFoundData<object>();
        _db.SolarLogs.Remove(log);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Solar log archived.");
    }
}
