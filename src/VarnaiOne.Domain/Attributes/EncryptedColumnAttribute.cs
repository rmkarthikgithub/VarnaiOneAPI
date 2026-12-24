namespace VarnaiOne.Domain.Attributes;

/// <summary>
/// Marks a string property as encrypted at rest with AES-256-GCM in SQL Server.
/// Never apply this to searchable foreign keys or index keys.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class EncryptedColumnAttribute : Attribute
{
}
