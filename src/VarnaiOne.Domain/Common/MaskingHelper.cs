namespace VarnaiOne.Domain.Common;

/// <summary>
/// Helper utilities for producing masked representations of sensitive account and policy numbers.
/// </summary>
public static class MaskingHelper
{
    public static string ExtractLast4(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return string.Empty;

        var trimmed = rawValue.Trim();
        return trimmed.Length <= 4 ? trimmed : trimmed[^4..];
    }

    public static string MaskIdentifier(string? last4OrRaw, int visibleTail = 4)
    {
        if (string.IsNullOrWhiteSpace(last4OrRaw))
            return "XXXX-XXXX-XXXX";

        var trimmed = last4OrRaw.Trim();
        var tail = trimmed.Length <= visibleTail ? trimmed : trimmed[^visibleTail..];
        return $"XXXX-XXXX-{tail}";
    }
}
