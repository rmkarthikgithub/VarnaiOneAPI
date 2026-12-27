using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Infrastructure.Options;
using VarnaiOne.Infrastructure.Persistence;
using VarnaiOne.Infrastructure.Security;
using VarnaiOne.Infrastructure.Services;

namespace VarnaiOne.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EncryptionOptions>(options =>
        {
            var section = configuration.GetSection(EncryptionOptions.SectionName);
            options.KeyBase64 = section[nameof(EncryptionOptions.KeyBase64)];
            options.PreviousKeyBase64 = section[nameof(EncryptionOptions.PreviousKeyBase64)];
        });
        services.Configure<JwtOptions>(options =>
        {
            var section = configuration.GetSection(JwtOptions.SectionName);
            options.ValidIssuer = section[nameof(JwtOptions.ValidIssuer)];
            options.ValidAudience = section[nameof(JwtOptions.ValidAudience)];
            options.Secret = section[nameof(JwtOptions.Secret)];
            options.JwksUrl = section[nameof(JwtOptions.JwksUrl)];
        });

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IEncryptionService, AesGcmEncryptionService>();

        var connectionString = configuration.GetConnectionString("VarnaiOneDb")
            ?? throw new InvalidOperationException("Connection string 'VarnaiOneDb' is not configured.");

        services.AddDbContext<VarnaiOneDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "audit");
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
            });
        });

        services.AddScoped<IVarnaiOneDbContext>(sp => sp.GetRequiredService<VarnaiOneDbContext>());
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IEmiCalculatorService, EmiCalculatorService>();
        services.AddScoped<ICreditCardBillParser, PdfCreditCardBillParser>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IAlertAggregatorService, AlertAggregatorService>();
        services.AddScoped<IFcmNotificationService, FcmNotificationService>();
        services.AddHostedService<DailyAlertAggregatorWorker>();

        return services;
    }
}
