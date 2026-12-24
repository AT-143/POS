using System.Globalization;

namespace RestaurantPOS.Invoicing.Rendering;

/// <summary>KOT header block (date, KOT - n, order type, items) printed above the customer bill.</summary>
public static class ThermalCounterKotBlockBuilder
{
    public sealed class Line
    {
        public required string ItemName { get; init; }

        public decimal Quantity { get; init; }

        public string? Notes { get; init; }
    }

    public sealed class Request
    {
        public required string OrderType { get; init; }

        public string? TokenNumber { get; init; }

        public string? BillNumber { get; init; }

        public DateTimeOffset PrintedAt { get; init; } = DateTimeOffset.Now;

        public int PaperWidthMm { get; init; } = 80;

        public required IReadOnlyList<Line> Lines { get; init; }
    }

    public static string Build(Request request)
    {
        var width = ThermalPaperLayout.CharsPerLine(request.PaperWidthMm);
        var kotNumber = PrintNumberFormatter.FormatForPrint(request.TokenNumber)
            .IfEmpty(PrintNumberFormatter.FormatForPrint(request.BillNumber));
        var lines = new List<string>
        {
            Center(request.PrintedAt.ToString("dd/MM/yy HH:mm", CultureInfo.InvariantCulture), width),
            Center($"**KOT - {kotNumber}**", width),
            Center($"**{FormatOrderType(request.OrderType)}**", width),
            new string('-', width),
            FormatTableHeader(width),
        };

        foreach (var line in request.Lines)
        {
            var name = string.IsNullOrWhiteSpace(line.ItemName) ? "Item" : line.ItemName.Trim();
            foreach (var nameRow in WrapWords(name, width))
            {
                lines.Add(nameRow);
            }

            var note = string.IsNullOrWhiteSpace(line.Notes) ? "--" : line.Notes.Trim();
            lines.Add(FormatNoteQtyRow(note, line.Quantity, width));
        }

        lines.Add(new string('-', width));
        lines.Add(string.Empty);
        return string.Join(Environment.NewLine, lines);
    }

    private static string FormatOrderType(string orderType) =>
        orderType switch
        {
            "DineIn" or "Dining" => "Dine In",
            "Takeaway" => "Take Away",
            "Pickup" => "Pick Up",
            _ => orderType.Replace('_', ' ').Trim(),
        };

    private static string FormatTableHeader(int width)
    {
        if (width <= 32)
        {
            return PadThreeColumns("Item", "Note", "Qty.", width);
        }

        return PadThreeColumns("Item", "Special Note", "Qty.", width);
    }

    private static string FormatNoteQtyRow(string note, decimal qty, int width)
    {
        var qtyText = qty % 1 == 0
            ? ((int)qty).ToString(CultureInfo.InvariantCulture)
            : qty.ToString("0.##", CultureInfo.InvariantCulture);
        return PadThreeColumns(string.Empty, note, qtyText, width);
    }

    private static string PadThreeColumns(string left, string middle, string right, int width)
    {
        var rightWidth = width <= 32 ? 3 : 4;
        var midWidth = width <= 32 ? 6 : 14;
        var rightCell = right.Length > rightWidth ? right[^rightWidth..] : right.PadLeft(rightWidth);
        var midCell = middle.Length > midWidth ? middle[..midWidth] : middle.PadLeft((midWidth + middle.Length) / 2).PadRight(midWidth);
        var leftWidth = Math.Max(1, width - midWidth - rightWidth);
        var leftCell = left.Length > leftWidth ? left[..leftWidth] : left;
        if (string.IsNullOrEmpty(leftCell))
        {
            return midCell + rightCell;
        }

        return leftCell.PadRight(leftWidth) + midCell + rightCell;
    }

    private static IEnumerable<string> WrapWords(string text, int width)
    {
        if (text.Length <= width)
        {
            yield return text;
            yield break;
        }

        var current = new System.Text.StringBuilder();
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.Length == 0)
            {
                current.Append(word);
                continue;
            }

            if (current.Length + 1 + word.Length <= width)
            {
                current.Append(' ').Append(word);
            }
            else
            {
                yield return current.ToString();
                current.Clear();
                current.Append(word);
            }
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }

    private static string Center(string text, int width)
    {
        if (text.Length >= width)
        {
            return text;
        }

        var pad = (width - text.Length) / 2;
        return new string(' ', pad) + text;
    }

    private static string IfEmpty(this string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;
}