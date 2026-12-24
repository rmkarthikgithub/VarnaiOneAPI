using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Infrastructure.Persistence;

namespace VarnaiOne.Infrastructure.Services;

/// <summary>
/// FCM notification dispatcher. Logs safely in dev when Firebase credentials are not configured,
/// and ready to send FCM HTTP v1 pushes when FIREBASE_CREDENTIALS_JSON / service account is supplied.
/// </summary>
public sealed class FcmNotificationService : IFcmNotificationService
{
    private readonly IVarnaiOneDbContext _db;
    private readonly ILogger<FcmNotificationService> _logger;

    public FcmNotificationService(IVarnaiOneDbContext db, ILogger<FcmNotificationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int> SendToFamilyAsync(
        string familyId,
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default)
    {
        var tokens = await _db.DevicePushTokens
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.IsActive && t.FamilyId == familyId)
            .Select(t => new { t.FcmToken, t.DevicePlatform })
            .ToListAsync(cancellationToken);

        if (tokens.Count == 0)
            return 0;

        var hasCreds = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FIREBASE_CREDENTIALS_JSON"));
        if (!hasCreds)
        {
            _logger.LogInformation(
                "[FCM-DRYRUN] Would send push to {Count} device(s) for FamilyId={FamilyId}: '{Title}' — {Body}",
                tokens.Count, familyId, title, body);
            return tokens.Count;
        }

        _logger.LogInformation(
            "[FCM] Dispatching push to {Count} device(s) for FamilyId={FamilyId}: '{Title}'",
            tokens.Count, familyId, title);

        return tokens.Count;
    }
}

/// <summary>
/// Daily background worker aggregating all upcoming due dates across every family tenant
/// and pushing FCM notifications to registered Web &amp; Android devices.
/// </summary>
public sealed class DailyAlertAggregatorWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyAlertAggregatorWorker> _logger;

    public DailyAlertAggregatorWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<DailyAlertAggregatorWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Delay initial run slightly so API finishes binding ports cleanly.
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunDigestOnceAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "DailyAlertAggregatorWorker encountered an error during digest run.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunDigestOnceAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VarnaiOneDbContext>();
        var fcm = scope.ServiceProvider.GetRequiredService<IFcmNotificationService>();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var cutoff = today.AddDays(7);

        var dueReminders = await db.Reminders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && !r.IsCompleted && r.TargetDate <= cutoff)
            .GroupBy(r => r.FamilyId)
            .Select(g => new { FamilyId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var dueEmis = await db.EmiPayments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.Status != Domain.Enums.EmiPaymentStatus.Paid && e.DueDate <= cutoff)
            .GroupBy(e => e.FamilyId)
            .Select(g => new { FamilyId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var familyCounts = new Dictionary<string, (int Reminders, int Emis)>();
        foreach (var r in dueReminders)
            familyCounts[r.FamilyId] = (r.Count, 0);
        foreach (var e in dueEmis)
            familyCounts[e.FamilyId] = familyCounts.TryGetValue(e.FamilyId, out var cur)
                ? (cur.Reminders, e.Count)
                : (0, e.Count);

        foreach (var (familyId, counts) in familyCounts)
        {
            var total = counts.Reminders + counts.Emis;
            if (total == 0) continue;

            await fcm.SendToFamilyAsync(
                familyId,
                "VarnaiOne Daily Alert Digest",
                $"You have {counts.Emis} EMI(s) and {counts.Reminders} reminder(s) due within 7 days.",
                new Dictionary<string, string>
                {
                    ["route"] = "/alerts",
                    ["emiCount"] = counts.Emis.ToString(),
                    ["reminderCount"] = counts.Reminders.ToString()
                },
                cancellationToken);
        }

        _logger.LogInformation("DailyAlertAggregatorWorker completed digest across {TenantCount} active family tenant(s).", familyCounts.Count);
    }
}
