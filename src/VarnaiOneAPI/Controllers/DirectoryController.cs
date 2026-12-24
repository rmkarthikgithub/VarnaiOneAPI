using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Entities.Directory;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class DirectoryController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public DirectoryController(IVarnaiOneDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetContacts([FromQuery] DirectoryRole? role, [FromQuery] string? q, CancellationToken ct)
    {
        var query = _db.DirectoryContacts.AsNoTracking().AsQueryable();
        if (role.HasValue) query = query.Where(c => c.Role == role.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(c => c.Name.Contains(term) || c.Phone.Contains(term) || (c.Location != null && c.Location.Contains(term)));
        }

        var items = await query.OrderByDescending(c => c.IsPreferred).ThenByDescending(c => c.Rating).ThenBy(c => c.Name).ToListAsync(ct);
        return OkData<object>(items);
    }

    public sealed record SaveContactRequest(
        string Name, DirectoryRole Role, string? CompanyName, string Phone, string? AlternatePhone,
        string? Email, string? Location, decimal? Rating, bool IsPreferred, string? Notes);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreateContact([FromBody] SaveContactRequest req, CancellationToken ct)
    {
        var c = new DirectoryContact
        {
            Name = req.Name.Trim(), Role = req.Role, CompanyName = req.CompanyName?.Trim(),
            Phone = req.Phone.Trim(), AlternatePhone = req.AlternatePhone?.Trim(),
            Email = req.Email?.Trim(), Location = req.Location?.Trim(),
            Rating = req.Rating.HasValue ? Math.Clamp(req.Rating.Value, 0m, 5m) : null,
            IsPreferred = req.IsPreferred, Notes = req.Notes?.Trim()
        };
        _db.DirectoryContacts.Add(c);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { c.Id, c.Name }, "Contact added.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateContact(Guid id, [FromBody] SaveContactRequest req, CancellationToken ct)
    {
        var c = await _db.DirectoryContacts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFoundData<object>("Contact not found.");
        c.Name = req.Name.Trim();
        c.Role = req.Role;
        c.CompanyName = req.CompanyName?.Trim();
        c.Phone = req.Phone.Trim();
        c.AlternatePhone = req.AlternatePhone?.Trim();
        c.Email = req.Email?.Trim();
        c.Location = req.Location?.Trim();
        c.Rating = req.Rating.HasValue ? Math.Clamp(req.Rating.Value, 0m, 5m) : null;
        c.IsPreferred = req.IsPreferred;
        c.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { c.Id }, "Contact updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteContact(Guid id, CancellationToken ct)
    {
        var c = await _db.DirectoryContacts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (c is null) return NotFoundData<object>();
        _db.DirectoryContacts.Remove(c);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Contact removed.");
    }
}
