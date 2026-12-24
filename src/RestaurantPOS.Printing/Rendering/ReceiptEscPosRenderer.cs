namespace RestaurantPOS.Printing.Rendering;

using System.Text;
using RestaurantPOS.Printing.EscPos;

/// <summary>Turns thermal bill preview text (with **bold** markers) into ESC/POS bytes.</summary>
public static class ReceiptEscPosRenderer
{
    public static byte[] Render(string markedUpText, int paperWidthMm)
    {
        var builder = new EscPosBuilder(paperWidthMm).Initialize();
        if (string.IsNullOrEmpty(markedUpText))
        {
            return builder.Build();
        }

        var lines = markedUpText.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        foreach (var rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine))
            {
                builder.TextLine(string.Empty);
                continue;
            }

            var dimLine = rawLine.StartsWith("__", StringComparison.Ordinal)
                && rawLine.EndsWith("__", StringComparison.Ordinal)
                && rawLine.Length > 4;
            if (dimLine)
            {
                builder.TextLine(rawLine[2..^2]);
                continue;
            }

            var plain = rawLine.Replace("**", string.Empty, StringComparison.Ordinal);
            var hasBoldMarker = rawLine.Contains("**", StringComparison.Ordinal);

            if (hasBoldMarker && IsCenteredLine(rawLine, plain))
            {
                builder.BoldCenter(plain.Trim());
                continue;
            }

            if (hasBoldMarker)
            {
                builder.BoldLine(plain);
                continue;
            }

            builder.TextLine(rawLine);
        }

        return builder.Build();
    }

    private static bool IsCenteredLine(string rawLine, string plain)
    {
        if (string.IsNullOrWhiteSpace(plain))
        {
            return false;
        }

        var leadingSpaces = rawLine.Length - rawLine.TrimStart().Length;
        return leadingSpaces >= 2;
    }
}