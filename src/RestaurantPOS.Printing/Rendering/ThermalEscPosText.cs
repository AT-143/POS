namespace RestaurantPOS.Printing.Rendering;

/// <summary>Normalizes text for ESC/POS thermal printers (often CP437 / no Unicode ₹).</summary>
public static class ThermalEscPosText
{
    public static string SanitizeLine(string? line)
    {
        if (string.IsNullOrEmpty(line))
        {
            return line ?? string.Empty;
        }

        return line
            .Replace("₹ ", "Rs. ", StringComparison.Ordinal)
            .Replace("₹", "Rs.", StringComparison.Ordinal)
            .Replace("\u20B9", "Rs.", StringComparison.Ordinal);
    }
}