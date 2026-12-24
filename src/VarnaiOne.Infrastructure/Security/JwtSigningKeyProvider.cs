using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace VarnaiOne.Infrastructure.Security;

/// <summary>
/// Mirrors VarnaiAPI's JwtSigningKeyProvider so VarnaiOneAPI validates tokens issued by VarnaiAPI
/// using the exact same signing key resolution, while blocking leaked repository defaults in Production.
/// </summary>
public static class JwtSigningKeyProvider
{
    private const string LeakedDefaultSecret = "VarnaiManagementAPI_SuperSecretKey_2026_SecureKey_Min32Chars!";
    private static readonly byte[] _ephemeralDevKey = RandomNumberGenerator.GetBytes(64);

    public static SymmetricSecurityKey ResolveSigningKey(IConfiguration configuration, IHostEnvironment env)
    {
        var raw = Environment.GetEnvironmentVariable("JwtSettings__Secret")?.Trim()
                  ?? configuration["JwtSettings:Secret"]?.Trim();

        bool isInvalid = string.IsNullOrWhiteSpace(raw)
                         || raw.Length < 32
                         || string.Equals(raw, LeakedDefaultSecret, StringComparison.Ordinal);

        if (!isInvalid)
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(raw!));
        }

        if (env.IsProduction())
        {
            throw new InvalidOperationException(
                "JwtSettings:Secret is missing, too short (<32 chars), or uses the leaked repository default in Production. Configure the shared VarnaiAPI signing secret via environment variables or Key Vault.");
        }

        // Ephemeral key in non-Production if no shared VarnaiAPI secret is configured locally.
        return new SymmetricSecurityKey(_ephemeralDevKey);
    }
}
