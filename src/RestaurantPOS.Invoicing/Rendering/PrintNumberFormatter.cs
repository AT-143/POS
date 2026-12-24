namespace RestaurantPOS.Invoicing.Rendering;

/// <summary>Counter-friendly numbers on thermal slips (1, 2, 27 — not T001 or BL261224-0054).</summary>
public static class PrintNumberFormatter
{
    public static string FormatForPrint(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return string.Empty;
        }

        var value = stored.Trim();
        var dash = value.LastIndexOf('-');
        if (dash >= 0 && dash < value.Length - 1)
        {
            var tail = value[(dash + 1)..];
            if (tail.All(char.IsDigit))
            {
                return TrimLeadingZeros(tail);
            }
        }

        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length == 0 ? value : TrimLeadingZeros(digits);
    }

    private static string TrimLeadingZeros(string digits) =>
        string.IsNullOrEmpty(digits) ? "0" : digits.TrimStart('0').IfEmpty("0");

    private static string IfEmpty(this string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;
}