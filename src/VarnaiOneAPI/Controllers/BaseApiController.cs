using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VarnaiOne.Application.Common.Models;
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
}
