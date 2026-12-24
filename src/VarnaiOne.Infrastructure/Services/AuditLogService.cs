using Microsoft.Extensions.Logging;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Entities.Audit;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Infrastructure.Services;

public sealed class AuditLogService : IAuditLogService
{
    private readonly IVarnaiOneDbContext _dbContext;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(
        IVarnaiOneDbContext dbContext,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        ILogger<AuditLogService> logger)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _logger = logger;
    }

    public async Task LogAsync(
        AuditAction action,
        string module,
        string? entityName = null,
        string? entityId = null,
        string? changedFieldsJson = null,
        string? metadataJson = null,
        int? statusCode = null,
        string? httpMethod = null,
        string? requestPath = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entry = new ActivityLog
            {
                FamilyId = _currentUser.FamilyId ?? "__UNAUTHENTICATED__",
                UserId = _currentUser.UserId ?? "anonymous",
                UserName = _currentUser.UserName,
                Action = action,
                Module = module,
                EntityName = entityName,
                EntityId = entityId,
                HttpMethod = httpMethod,
                RequestPath = requestPath,
                StatusCode = statusCode,
                IpAddress = _currentUser.IpAddress,
                UserAgent = Truncate(_currentUser.UserAgent, 500),
                CorrelationId = _currentUser.CorrelationId,
                ChangedFieldsJson = changedFieldsJson,
                MetadataJson = metadataJson,
                OccurredAtUtc = _dateTime.UtcNow,
                CreatedBy = _currentUser.UserId ?? "system",
                CreatedAt = _dateTime.UtcNow
            };

            _dbContext.ActivityLogs.Add(entry);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // Log failure structurally without exposing sensitive payloads or crashing caller response.
            _logger.LogError(ex, "Failed to persist audit ActivityLog entry for Action={Action}, Module={Module}", action, module);
        }
    }

    private static string? Truncate(string? value, int maxLen) =>
        string.IsNullOrEmpty(value) || value.Length <= maxLen ? value : value[..maxLen];
}
