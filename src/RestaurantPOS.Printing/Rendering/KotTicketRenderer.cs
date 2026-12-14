using RestaurantPOS.Printing.EscPos;
using RestaurantPOS.Printing.Models;

namespace RestaurantPOS.Printing.Rendering;

public static class KotTicketRenderer
{
    public static byte[] RenderEscPos(KotPrintDocument document, int paperWidthMm) =>
        RenderEscPos(document, paperWidthMm, new EscPosBuilder(paperWidthMm));

    public static byte[] RenderEscPos(KotPrintDocument document, int paperWidthMm, EscPosBuilder builder)
    {
        builder.Initialize();
        builder.Center(document.IsIncremental ? "KOT (ADD)" : "KITCHEN ORDER");
        builder.BoldLine(document.KitchenStation);
        builder.TextLine($"Ticket: {document.TicketNumber}");
        builder.TextLine($"Order: {document.OrderNumber}");
        if (!string.IsNullOrWhiteSpace(document.TokenNumber))
        {
            builder.TextLine($"Token: {document.TokenNumber}");
        }

        builder.TextLine(document.CreatedAt.ToString("g"));
        builder.Separator();

        foreach (var line in document.Lines)
        {
            var prefix = line.IsCancelled ? "CANC " : line.IsIncremental ? "+ " : string.Empty;
            builder.BoldLine($"{prefix}{line.Quantity:0.##} x {line.ItemName}");
            if (!string.IsNullOrWhiteSpace(line.Notes))
            {
                builder.TextLine($"  Note: {line.Notes}");
            }
        }

        builder.Separator();
        builder.Center("--- END KOT ---");
        return builder.Build();
    }

    public static string RenderPreviewText(KotPrintDocument document, int paperWidthMm)
    {
        var bytes = RenderEscPos(document, paperWidthMm, new EscPosBuilder(paperWidthMm));
        return System.Text.Encoding.UTF8.GetString(bytes.Where(b => b is >= 32 and <= 126 or (byte)'\n').ToArray());
    }
}