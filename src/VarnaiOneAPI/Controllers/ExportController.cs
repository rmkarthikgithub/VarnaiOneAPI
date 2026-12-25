using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOneAPI.Security;

namespace VarnaiOneAPI.Controllers;

[Authorize(Policy = AuthPolicies.FamilyAdminOnly)]
[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class ExportController : BaseApiController
{
    private readonly IExportService _exportService;

    public ExportController(IExportService exportService) => _exportService = exportService;

    /// <summary>
    /// Exports module data as CSV or JSON for long-term family backups.
    /// Sensitive encrypted fields remain masked. Every export is audit-logged.
    /// </summary>
    [HttpGet("{module}")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<IActionResult> ExportModule(string module, [FromQuery] string format = "json", CancellationToken ct = default)
    {
        var result = await _exportService.ExportModuleAsync(module, format, ct);
        return File(result.Content, result.ContentType, result.FileName);
    }
}
