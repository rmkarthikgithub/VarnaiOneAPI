using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Infrastructure.Security;
using VarnaiOne.Infrastructure.Services;

namespace VarnaiOne.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for `dotnet ef migrations` and `dotnet ef database update`.
/// </summary>
public sealed class VarnaiOneDbContextFactory : IDesignTimeDbContextFactory<VarnaiOneDbContext>
{
    public VarnaiOneDbContext CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("VARNAIONE_CONNECTION_STRING")
                   ?? "Server=.\\SQLEXPRESS;Database=VarnaiOne;Trusted_Connection=True;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<VarnaiOneDbContext>();
        optionsBuilder.UseSqlServer(conn, sql =>
        {
            sql.MigrationsHistoryTable("__EFMigrationsHistory", "audit");
            sql.EnableRetryOnFailure(maxRetryCount: 3);
        });

        var designTimeKey = RandomNumberGenerator.GetBytes(32);
        return new VarnaiOneDbContext(
            optionsBuilder.Options,
            new DesignTimeCurrentUserService(),
            new DateTimeProvider(),
            new AesGcmEncryptionService(designTimeKey));
    }

    private sealed class DesignTimeCurrentUserService : ICurrentUserService
    {
        public bool IsAuthenticated => false;
        public string? UserId => "ef-design-time";
        public string? UserName => "ef-design-time";
        public string? Role => "System";
        public string? FamilyId => "__DESIGN_TIME__";
        public string? AppScope => "DesignTime";
        public string? IpAddress => null;
        public string? UserAgent => null;
        public string? CorrelationId => null;
    }
}
