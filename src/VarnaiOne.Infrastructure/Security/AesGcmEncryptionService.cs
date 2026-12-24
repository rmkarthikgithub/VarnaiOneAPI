using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Infrastructure.Options;

namespace VarnaiOne.Infrastructure.Security;

/// <summary>
/// AES-256-GCM authenticated encryption service for sensitive columns at rest.
/// Wire format: "v1:&lt;base64(nonce[12] || tag[16] || ciphertext)&gt;"
/// Keys are resolved from environment variables / configuration (Key Vault), never hardcoded.
/// Supports seamless rotation via VARNAIONE_ENCRYPTION_KEY_PREVIOUS / Encryption:PreviousKeyBase64.
/// </summary>
public sealed class AesGcmEncryptionService : IEncryptionService
{
    private const string PrefixV1 = "v1:";
    private const int KeySizeBytes = 32;   // 256-bit
    private const int NonceSizeBytes = 12; // 96-bit recommended for GCM
    private const int TagSizeBytes = 16;   // 128-bit authentication tag

    private static readonly byte[] _ephemeralDevKey = RandomNumberGenerator.GetBytes(KeySizeBytes);

    private readonly byte[] _primaryKey;
    private readonly byte[]? _previousKey;

    public AesGcmEncryptionService(
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<AesGcmEncryptionService>? logger = null)
    {
        var rawKey = Environment.GetEnvironmentVariable(EncryptionOptions.EnvKeyName)
                     ?? configuration[$"{EncryptionOptions.SectionName}:KeyBase64"];

        if (!string.IsNullOrWhiteSpace(rawKey))
        {
            _primaryKey = DecodeAndValidateKey(rawKey.Trim(), EncryptionOptions.EnvKeyName);
        }
        else if (environment.IsProduction())
        {
            throw new InvalidOperationException(
                $"AES-256-GCM encryption key is required in Production. Set environment variable '{EncryptionOptions.EnvKeyName}' or configuration '{EncryptionOptions.SectionName}:KeyBase64' to a Base64-encoded 32-byte key.");
        }
        else
        {
            _primaryKey = _ephemeralDevKey;
            logger?.LogWarning(
                "Using ephemeral process-local AES-256-GCM key because '{EnvVar}' / '{ConfigKey}' is not configured. Do NOT rely on this for persisted encrypted records across restarts.",
                EncryptionOptions.EnvKeyName,
                $"{EncryptionOptions.SectionName}:KeyBase64");
        }

        var rawPrev = Environment.GetEnvironmentVariable(EncryptionOptions.EnvPreviousKeyName)
                      ?? configuration[$"{EncryptionOptions.SectionName}:PreviousKeyBase64"];
        if (!string.IsNullOrWhiteSpace(rawPrev))
        {
            _previousKey = DecodeAndValidateKey(rawPrev.Trim(), EncryptionOptions.EnvPreviousKeyName);
        }
    }

    /// <summary>
    /// Explicit constructor for EF Core design-time / unit testing with a supplied 32-byte key.
    /// </summary>
    internal AesGcmEncryptionService(byte[] primaryKey, byte[]? previousKey = null)
    {
        if (primaryKey.Length != KeySizeBytes)
            throw new ArgumentException($"AES-256-GCM key must be {KeySizeBytes} bytes.", nameof(primaryKey));
        if (previousKey is not null && previousKey.Length != KeySizeBytes)
            throw new ArgumentException($"Previous AES-256-GCM key must be {KeySizeBytes} bytes.", nameof(previousKey));

        _primaryKey = primaryKey;
        _previousKey = previousKey;
    }

    public string Encrypt(string plainText)
    {
        if (plainText is null)
            throw new ArgumentNullException(nameof(plainText));

        if (plainText.Length == 0)
            return string.Empty;

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var nonce = new byte[NonceSizeBytes];
        RandomNumberGenerator.Fill(nonce);

        var cipherBytes = new byte[plainBytes.Length];
        var tag = new byte[TagSizeBytes];

        using (var aes = new AesGcm(_primaryKey, TagSizeBytes))
        {
            aes.Encrypt(nonce, plainBytes, cipherBytes, tag);
        }

        var payload = new byte[NonceSizeBytes + TagSizeBytes + cipherBytes.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, NonceSizeBytes);
        Buffer.BlockCopy(tag, 0, payload, NonceSizeBytes, TagSizeBytes);
        Buffer.BlockCopy(cipherBytes, 0, payload, NonceSizeBytes + TagSizeBytes, cipherBytes.Length);

        return string.Concat(PrefixV1, Convert.ToBase64String(payload));
    }

    public string Decrypt(string cipherText)
    {
        if (cipherText is null)
            throw new ArgumentNullException(nameof(cipherText));

        if (cipherText.Length == 0)
            return string.Empty;

        if (!cipherText.StartsWith(PrefixV1, StringComparison.Ordinal))
            throw new CryptographicException("Unsupported ciphertext format or unencrypted payload.");

        var payload = Convert.FromBase64String(cipherText[PrefixV1.Length..]);
        if (payload.Length < NonceSizeBytes + TagSizeBytes)
            throw new CryptographicException("Ciphertext payload is truncated.");

        var nonce = payload.AsSpan(0, NonceSizeBytes);
        var tag = payload.AsSpan(NonceSizeBytes, TagSizeBytes);
        var cipherBytes = payload.AsSpan(NonceSizeBytes + TagSizeBytes);

        try
        {
            return DecryptWithKey(_primaryKey, nonce, cipherBytes, tag);
        }
        catch (AuthenticationTagMismatchException) when (_previousKey is not null)
        {
            return DecryptWithKey(_previousKey, nonce, cipherBytes, tag);
        }
    }

    public string? EncryptNullable(string? plainText) =>
        string.IsNullOrEmpty(plainText) ? plainText : Encrypt(plainText);

    public string? DecryptNullable(string? cipherText) =>
        string.IsNullOrEmpty(cipherText) ? cipherText : Decrypt(cipherText);

    private static string DecryptWithKey(byte[] key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> cipherBytes, ReadOnlySpan<byte> tag)
    {
        var plainBytes = new byte[cipherBytes.Length];
        using var aes = new AesGcm(key, TagSizeBytes);
        aes.Decrypt(nonce, cipherBytes, tag, plainBytes);
        return Encoding.UTF8.GetString(plainBytes);
    }

    private static byte[] DecodeAndValidateKey(string base64Key, string sourceName)
    {
        try
        {
            var key = Convert.FromBase64String(base64Key);
            if (key.Length != KeySizeBytes)
            {
                throw new InvalidOperationException(
                    $"'{sourceName}' must decode to exactly {KeySizeBytes} bytes (256 bits) for AES-256-GCM, got {key.Length} bytes.");
            }
            return key;
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException($"'{sourceName}' is not valid Base64.", ex);
        }
    }
}
