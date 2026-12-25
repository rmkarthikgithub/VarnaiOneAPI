using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Vehicles;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class VehiclesController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public VehiclesController(IVarnaiOneDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetVehicles(CancellationToken ct)
    {
        var items = await _db.Vehicles.AsNoTracking()
            .Include(v => v.PrimaryOwnerMember)
            .Include(v => v.MaintenanceLogs.OrderByDescending(m => m.ServiceDate))
            .Select(v => new
            {
                v.Id, v.VehicleType, v.Make, v.Model, v.YearOfManufacture, v.RegistrationNumber,
                v.PrimaryOwnerMemberId, ownerName = v.PrimaryOwnerMember != null ? v.PrimaryOwnerMember.Name : null,
                v.PurchaseDate, v.PurchasePrice, v.EstimatedResalePrice, v.CurrentOdometerKm,
                v.InsuranceExpiryDate, v.PucExpiryDate, v.NextServiceDueDate, v.NextServiceDueKm,
                v.FuelType, v.Notes,
                totalMaintenanceCost = v.MaintenanceLogs.Sum(m => m.Cost),
                maintenanceLogs = v.MaintenanceLogs.Select(m => new { m.Id, m.ServiceDate, m.ServiceType, m.OdometerKm, m.Cost, m.NextDueDate, m.Notes })
            })
            .ToListAsync(ct);

        return OkData<object>(items);
    }

    public sealed record SaveVehicleRequest(
        VehicleType VehicleType, string Make, string Model, int? YearOfManufacture, string? RegistrationNumber,
        Guid? PrimaryOwnerMemberId, DateOnly? PurchaseDate, decimal? PurchasePrice, decimal? EstimatedResalePrice,
        int? CurrentOdometerKm, DateOnly? InsuranceExpiryDate, DateOnly? PucExpiryDate,
        DateOnly? NextServiceDueDate, int? NextServiceDueKm, string? FuelType, string? Notes);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateVehicle([FromBody] SaveVehicleRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.PrimaryOwnerMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var v = new Vehicle
        {
            VehicleType = req.VehicleType, Make = req.Make.Trim(), Model = req.Model.Trim(),
            YearOfManufacture = req.YearOfManufacture, RegistrationNumber = req.RegistrationNumber?.Trim().ToUpperInvariant(),
            PrimaryOwnerMemberId = req.PrimaryOwnerMemberId, PurchaseDate = req.PurchaseDate,
            PurchasePrice = req.PurchasePrice, EstimatedResalePrice = req.EstimatedResalePrice,
            CurrentOdometerKm = req.CurrentOdometerKm, InsuranceExpiryDate = req.InsuranceExpiryDate,
            PucExpiryDate = req.PucExpiryDate, NextServiceDueDate = req.NextServiceDueDate,
            NextServiceDueKm = req.NextServiceDueKm, FuelType = req.FuelType?.Trim(), Notes = req.Notes?.Trim()
        };
        _db.Vehicles.Add(v);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { v.Id }, "Vehicle added.");
    }

    public sealed record AddMaintenanceRequest(DateOnly ServiceDate, VehicleServiceType ServiceType, int? OdometerKm, decimal Cost, Guid? ServiceProviderId, DateOnly? NextDueDate, string? InvoiceUrl, string? Notes);

    [HttpPost("{vehicleId:guid}/maintenance")]
    public async Task<ActionResult<ApiResponse<object>>> AddMaintenance(Guid vehicleId, [FromBody] AddMaintenanceRequest req, CancellationToken ct)
    {
        var v = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == vehicleId, ct);
        if (v is null) return NotFoundData<object>("Vehicle not found.");
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.ServiceProviderId, ct))
            return BadRequestData<object>("Invalid service provider reference.");

        var log = new VehicleMaintenanceLog
        {
            VehicleId = vehicleId, ServiceDate = req.ServiceDate, ServiceType = req.ServiceType,
            OdometerKm = req.OdometerKm, Cost = req.Cost, ServiceProviderId = req.ServiceProviderId,
            NextDueDate = req.NextDueDate, InvoiceUrl = req.InvoiceUrl?.Trim(), Notes = req.Notes?.Trim()
        };
        if (req.OdometerKm.HasValue && (!v.CurrentOdometerKm.HasValue || req.OdometerKm > v.CurrentOdometerKm))
            v.CurrentOdometerKm = req.OdometerKm;
        if (req.NextDueDate.HasValue)
            v.NextServiceDueDate = req.NextDueDate;

        _db.VehicleMaintenanceLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { log.Id }, "Maintenance log added.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateVehicle(Guid id, [FromBody] SaveVehicleRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.PrimaryOwnerMemberId, ct))
            return BadRequestData<object>("Invalid family member reference.");
        var v = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (v is null) return NotFoundData<object>("Vehicle not found.");
        v.VehicleType = req.VehicleType;
        v.Make = req.Make.Trim();
        v.Model = req.Model.Trim();
        v.YearOfManufacture = req.YearOfManufacture;
        v.RegistrationNumber = req.RegistrationNumber?.Trim().ToUpperInvariant();
        v.PrimaryOwnerMemberId = req.PrimaryOwnerMemberId;
        v.PurchaseDate = req.PurchaseDate;
        v.PurchasePrice = req.PurchasePrice;
        v.EstimatedResalePrice = req.EstimatedResalePrice;
        v.CurrentOdometerKm = req.CurrentOdometerKm;
        v.InsuranceExpiryDate = req.InsuranceExpiryDate;
        v.PucExpiryDate = req.PucExpiryDate;
        v.NextServiceDueDate = req.NextServiceDueDate;
        v.NextServiceDueKm = req.NextServiceDueKm;
        v.FuelType = req.FuelType?.Trim();
        v.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { v.Id }, "Vehicle updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteVehicle(Guid id, CancellationToken ct)
    {
        var v = await _db.Vehicles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (v is null) return NotFoundData<object>();
        _db.Vehicles.Remove(v);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Vehicle archived.");
    }
}
