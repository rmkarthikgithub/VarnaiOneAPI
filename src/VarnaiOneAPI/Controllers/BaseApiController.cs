using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Common;
using VarnaiOneAPI.Security;

namespace VarnaiOneAPI.Controllers;

[ApiController]
[Authorize(Policy = AuthPolicies.RequireFamilyTenant)]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult<ApiResponse<T>> OkData<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message, HttpContext.TraceIdentifier));

    protected ActionResult<ApiResponse<T>> CreatedData<T>(T data, string? message = null) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse<T>.Ok(data, message, HttpContext.TraceIdentifier));

    protected ActionResult<ApiResponse<T>> NotFoundData<T>(string message = "Record not found.") =>
        NotFound(ApiResponse<T>.Fail(message, HttpContext.TraceIdentifier));

    protected ActionResult<ApiResponse<T>> BadRequestData<T>(string message) =>
        BadRequest(ApiResponse<T>.Fail(message, HttpContext.TraceIdentifier));

    /// <summary>
    /// Verifies that a submitted foreign key ID belongs to the authenticated caller's FamilyId
    /// (EF Core Global Query Filters restrict SELECTs, not raw FK writes).
    /// </summary>
    protected static async Task<bool> ExistsInTenantAsync<TEntity>(
        DbSet<TEntity> dbSet,
        Guid? id,
        CancellationToken ct)
        where TEntity : BaseEntity
    {
        if (!id.HasValue || id.Value == Guid.Empty)
            return true;

        return await dbSet.AsNoTracking().AnyAsync(e => e.Id == id.Value, ct);
    }
}
