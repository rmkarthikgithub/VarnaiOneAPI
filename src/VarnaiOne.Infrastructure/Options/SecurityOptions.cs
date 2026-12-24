namespace VarnaiOne.Infrastructure.Options;

public sealed class EncryptionOptions
{
    public const string SectionName = "Encryption";
    public const string EnvKeyName = "VARNAIONE_ENCRYPTION_KEY";
    public const string EnvPreviousKeyName = "VARNAIONE_ENCRYPTION_KEY_PREVIOUS";

    /// <summary>
    /// Base64-encoded 32-byte (256-bit) AES-GCM master key. Never hardcode in source control.
    /// </summary>
    public string? KeyBase64 { get; set; }

    /// <summary>
    /// Optional previous Base64-encoded 32-byte key used strictly for decrypting legacy ciphertexts during key rotation.
    /// </summary>
    public string? PreviousKeyBase64 { get; set; }
}

public sealed class JwtOptions
{
    public const string SectionName = "JwtSettings";

    public string? ValidIssuer { get; set; }
    public string? ValidAudience { get; set; }
    public string? Secret { get; set; }
    public string? JwksUrl { get; set; }
}
