using System.Security.Claims;
using VarnaiOne.Application.Common.Interfaces;

namespace VarnaiOneAPI.Security;

/// <summary>
/// Extracts authenticated caller identity and tenant (FamilyId) strictly from verified JWT claims
/// issued by VarnaiAPI. Never trusts headers or query parameters for UserId or FamilyId.
/// </summary>
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public string? UserId =>
        Principal?.FindFirstValue(CustomClaimTypes.UserId)
        ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? Principal?.FindFirstValue("sub");

    public string? UserName =>
        Principal?.FindFirstValue(ClaimTypes.Name)
        ?? Principal?.FindFirstValue("name");

    public string? Role =>
        Principal?.FindFirstValue(ClaimTypes.Role)
        ?? Principal?.FindFirstValue("role");

    public string? FamilyId =>
        Principal?.FindFirstValue(CustomClaimTypes.FamilyId)
        ?? Principal?.FindFirstValue("family_id")
        ?? Principal?.FindFirstValue("familyId");

    public string? AppScope => Principal?.FindFirstValue(CustomClaimTypes.AppScope);

    public string? IpAddress => _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent => _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();

    public string? CorrelationId => _httpContextAccessor.HttpContext?.TraceIdentifier;
}
