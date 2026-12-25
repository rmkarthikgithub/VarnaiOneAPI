using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOneAPI.Security;

namespace VarnaiOneAPI.Controllers;

[Authorize(Policy = AuthPolicies.FamilyAdminOnly)]
[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class AuditController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;

    public AuditController(IVarnaiOneDbContext db) => _db = db;

    [HttpGet("logs")]
    public async Task<ActionResult<ApiResponse<object>>> GetLogs(
        [FromQuery] string? module,
        [FromQuery] int take = 100,
        CancellationToken ct = default)
    {
        var query = _db.ActivityLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(module))
            query = query.Where(l => l.Module == module.Trim().ToLowerInvariant());

        var items = await query
            .OrderByDescending(l => l.OccurredAtUtc)
            .Take(Math.Clamp(take, 1, 500))
            .Select(l => new
            {
                l.Id, l.OccurredAtUtc, l.UserId, l.UserName, l.Action,
                l.Module, l.EntityName, l.EntityId, l.HttpMethod, l.RequestPath,
                l.StatusCode, l.IpAddress, l.CorrelationId
            })
            .ToListAsync(ct);

        return OkData<object>(items);
    }
}
