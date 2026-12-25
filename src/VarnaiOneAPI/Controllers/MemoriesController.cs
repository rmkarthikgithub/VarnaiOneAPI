using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Memories;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class MemoriesController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public MemoriesController(IVarnaiOneDbContext db) => _db = db;

    [HttpGet("trips")]
    public async Task<ActionResult<ApiResponse<object>>> GetTrips(CancellationToken ct)
    {
        var items = await _db.FamilyTrips.AsNoTracking()
            .Include(t => t.Memories.OrderByDescending(m => m.MemoryDate))
            .OrderByDescending(t => t.StartDate)
            .Select(t => new
            {
                t.Id, t.Title, t.Destination, t.StartDate, t.EndDate,
                t.BudgetAmount, t.ActualSpentAmount, t.ItineraryNotes,
                t.LinkedExpenseNotes, t.CoverPhotoUrl, t.Status,
                memoriesCount = t.Memories.Count,
                memories = t.Memories.Select(m => new { m.Id, m.MemoryDate, m.Title, m.Description, m.Tags, m.AlbumUrl, m.Location })
            })
            .ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveTripRequest(
        string Title, string Destination, DateOnly StartDate, DateOnly? EndDate,
        decimal? BudgetAmount, decimal? ActualSpentAmount, string? ItineraryNotes,
        string? LinkedExpenseNotes, string? CoverPhotoUrl, TripStatus Status);

    [HttpPost("trips")]
    public async Task<ActionResult<ApiResponse<object>>> CreateTrip([FromBody] SaveTripRequest req, CancellationToken ct)
    {
        var trip = new FamilyTrip
        {
            Title = req.Title.Trim(), Destination = req.Destination.Trim(),
            StartDate = req.StartDate, EndDate = req.EndDate,
            BudgetAmount = req.BudgetAmount, ActualSpentAmount = req.ActualSpentAmount,
            ItineraryNotes = req.ItineraryNotes?.Trim(), LinkedExpenseNotes = req.LinkedExpenseNotes?.Trim(),
            CoverPhotoUrl = req.CoverPhotoUrl?.Trim(), Status = req.Status
        };
        _db.FamilyTrips.Add(trip);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { trip.Id }, "Trip created.");
    }

    [HttpPut("trips/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateTrip(Guid id, [FromBody] SaveTripRequest req, CancellationToken ct)
    {
        var trip = await _db.FamilyTrips.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (trip is null) return NotFoundData<object>("Trip not found.");
        trip.Title = req.Title.Trim();
        trip.Destination = req.Destination.Trim();
        trip.StartDate = req.StartDate;
        trip.EndDate = req.EndDate;
        trip.BudgetAmount = req.BudgetAmount;
        trip.ActualSpentAmount = req.ActualSpentAmount;
        trip.ItineraryNotes = req.ItineraryNotes?.Trim();
        trip.LinkedExpenseNotes = req.LinkedExpenseNotes?.Trim();
        trip.CoverPhotoUrl = req.CoverPhotoUrl?.Trim();
        trip.Status = req.Status;
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { trip.Id }, "Trip updated.");
    }

    [HttpDelete("trips/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteTrip(Guid id, CancellationToken ct)
    {
        var trip = await _db.FamilyTrips.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (trip is null) return NotFoundData<object>();
        _db.FamilyTrips.Remove(trip);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Trip archived.");
    }

    [HttpGet("items")]
    public async Task<ActionResult<ApiResponse<object>>> GetMemories([FromQuery] Guid? tripId, CancellationToken ct)
    {
        var query = _db.MemoryItems.AsNoTracking().AsQueryable();
        if (tripId.HasValue) query = query.Where(m => m.TripId == tripId.Value);
        var items = await query.OrderByDescending(m => m.MemoryDate).ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveMemoryRequest(Guid? TripId, DateOnly MemoryDate, string Title, string? Description, string? Tags, string? AlbumUrl, string? Location);

    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<object>>> CreateMemory([FromBody] SaveMemoryRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyTrips, req.TripId, ct))
            return BadRequestData<object>("Invalid trip reference.");
        var item = new MemoryItem
        {
            TripId = req.TripId, MemoryDate = req.MemoryDate, Title = req.Title.Trim(),
            Description = req.Description?.Trim(), Tags = req.Tags?.Trim(),
            AlbumUrl = req.AlbumUrl?.Trim(), Location = req.Location?.Trim()
        };
        _db.MemoryItems.Add(item);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { item.Id }, "Memory saved.");
    }

    [HttpPut("items/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateMemory(Guid id, [FromBody] SaveMemoryRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyTrips, req.TripId, ct))
            return BadRequestData<object>("Invalid trip reference.");
        var item = await _db.MemoryItems.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (item is null) return NotFoundData<object>("Memory not found.");
        item.TripId = req.TripId;
        item.MemoryDate = req.MemoryDate;
        item.Title = req.Title.Trim();
        item.Description = req.Description?.Trim();
        item.Tags = req.Tags?.Trim();
        item.AlbumUrl = req.AlbumUrl?.Trim();
        item.Location = req.Location?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { item.Id }, "Memory updated.");
    }

    [HttpDelete("items/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteMemory(Guid id, CancellationToken ct)
    {
        var item = await _db.MemoryItems.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (item is null) return NotFoundData<object>();
        _db.MemoryItems.Remove(item);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Memory archived.");
    }
}
