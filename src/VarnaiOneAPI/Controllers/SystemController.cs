using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;

namespace VarnaiOneAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class SystemController : ControllerBase
{
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;

    public SystemController(ICurrentUserService currentUser, IDateTimeProvider dateTime)
    {
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    /// <summary>
    /// Verifies that the caller's VarnaiAPI JWT Bearer token is accepted and exposes the extracted tenant context.
    /// </summary>
    [HttpGet("auth-context")]
    public ActionResult<ApiResponse<object>> GetAuthContext()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            isAuthenticated = _currentUser.IsAuthenticated,
            userId = _currentUser.UserId,
            userName = _currentUser.UserName,
            role = _currentUser.Role,
            familyId = _currentUser.FamilyId,
            appScope = _currentUser.AppScope,
            hasFamilyTenantClaim = !string.IsNullOrWhiteSpace(_currentUser.FamilyId),
            serverTimeUtc = _dateTime.UtcNow
        }, "JWT context verified.", HttpContext.TraceIdentifier));
    }
}
