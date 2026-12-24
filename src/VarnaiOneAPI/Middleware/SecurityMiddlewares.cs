using System.Net;
using System.Text.Json;
using FluentValidation;
using Serilog.Context;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Middleware;

public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var incoming)
                            && !string.IsNullOrWhiteSpace(incoming)
            ? incoming.ToString().Trim()
            : context.TraceIdentifier;

        context.TraceIdentifier = correlationId;
        context.Response.Headers[HeaderName] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}

public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["X-XSS-Protection"] = "0";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
            if (!context.Request.Path.StartsWithSegments("/swagger"))
            {
                headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
                headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
                headers["Pragma"] = "no-cache";
            }
            return Task.CompletedTask;
        });

        await _next(context);
    }
}

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception on {Method} {Path} (CorrelationId: {CorrelationId})",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object payload;
        switch (exception)
        {
            case ValidationException validationException:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                payload = new
                {
                    success = false,
                    statusCode = context.Response.StatusCode,
                    message = "Validation failed.",
                    correlationId = context.TraceIdentifier,
                    errors = validationException.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    })
                };
                break;

            case UnauthorizedAccessException:
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                payload = new
                {
                    success = false,
                    statusCode = context.Response.StatusCode,
                    message = "You are not authorized to access this resource.",
                    correlationId = context.TraceIdentifier
                };
                break;

            case KeyNotFoundException:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                payload = new
                {
                    success = false,
                    statusCode = context.Response.StatusCode,
                    message = "The requested resource was not found.",
                    correlationId = context.TraceIdentifier
                };
                break;

            default:
                // Never expose internal exception messages or stack traces to clients.
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                payload = new
                {
                    success = false,
                    statusCode = context.Response.StatusCode,
                    message = "An unexpected error occurred. Please try again or contact support.",
                    correlationId = context.TraceIdentifier
                };
                break;
        }

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}

/// <summary>
/// Persists immutable audit.ActivityLogs for mutating requests, sensitive reveals,
/// data exports, and unauthorized/forbidden responses.
/// </summary>
public sealed class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IAuditLogService auditLogService, ICurrentUserService currentUser)
    {
        await _next(context);

        var path = context.Request.Path.Value ?? string.Empty;
        if (ShouldSkipPath(path))
            return;

        var method = context.Request.Method.ToUpperInvariant();
        var statusCode = context.Response.StatusCode;

        var isAuthFailure = statusCode is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden;
        var isMutation = method is "POST" or "PUT" or "PATCH" or "DELETE";
        var isReveal = path.Contains("/reveal", StringComparison.OrdinalIgnoreCase);
        var isExport = path.Contains("/export", StringComparison.OrdinalIgnoreCase);

        if (!isAuthFailure && !isMutation && !isReveal && !isExport)
            return;

        // Avoid failing audit insert when there is no authenticated tenant context yet.
        if (string.IsNullOrWhiteSpace(currentUser.FamilyId) && !isAuthFailure)
            return;

        var action = isAuthFailure
            ? AuditAction.AuthFailure
            : isReveal
                ? AuditAction.Reveal
                : isExport
                    ? AuditAction.Export
                    : method switch
                    {
                        "POST" => AuditAction.Create,
                        "PUT" or "PATCH" => AuditAction.Update,
                        "DELETE" => AuditAction.Delete,
                        _ => AuditAction.Access
                    };

        var module = ExtractModule(path);

        await auditLogService.LogAsync(
            action: action,
            module: module,
            statusCode: statusCode,
            httpMethod: method,
            requestPath: path);
    }

    private static bool ShouldSkipPath(string path) =>
        path.StartsWith("/health", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase);

    private static string ExtractModule(string path)
    {
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        // /api/{module}/... or /api/v1/{module}/...
        if (segments.Length >= 2 && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase))
        {
            if (segments.Length >= 3 && segments[1].StartsWith("v", StringComparison.OrdinalIgnoreCase) && int.TryParse(segments[1][1..], out _))
                return segments[2];
            return segments[1];
        }
        return "system";
    }
}
