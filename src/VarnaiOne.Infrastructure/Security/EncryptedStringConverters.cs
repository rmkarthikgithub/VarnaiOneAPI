using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using VarnaiOne.Application.Common.Interfaces;

namespace VarnaiOne.Infrastructure.Security;

/// <summary>
/// EF Core ValueConverter that transparently encrypts non-null string columns with AES-256-GCM.
/// </summary>
public sealed class EncryptedStringConverter : ValueConverter<string, string>
{
    public EncryptedStringConverter(IEncryptionService encryptionService)
        : base(
            plain => encryptionService.Encrypt(plain),
            cipher => encryptionService.Decrypt(cipher))
    {
    }
}

/// <summary>
/// EF Core ValueConverter that transparently encrypts nullable string columns with AES-256-GCM.
/// </summary>
public sealed class NullableEncryptedStringConverter : ValueConverter<string?, string?>
{
    public NullableEncryptedStringConverter(IEncryptionService encryptionService)
        : base(
            plain => encryptionService.EncryptNullable(plain),
            cipher => encryptionService.DecryptNullable(cipher))
    {
    }
}
