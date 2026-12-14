using RestaurantPOS.Gst;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Invoicing.Rendering;

/// <summary>Live preview text used by the desktop designer, print worker, and tests.</summary>
public static class InvoicePreviewBuilder
{
    public static string BuildPreviewText(InvoiceRenderContext context)
    {
        if (context.Template.LayoutKind is InvoiceLayoutKind.Thermal58 or InvoiceLayoutKind.Thermal80)
        {
            var restaurant = context.Template.Restaurant;
            var footer = string.IsNullOrWhiteSpace(context.Template.Footer.CustomText)
                ? "Thanks & Visit Again"
                : context.Template.Footer.CustomText!;

            return ThermalRestaurantBillPreviewBuilder.Build(new ThermalRestaurantBillPreviewBuilder.Request
            {
                RestaurantName = restaurant.LegalName,
                Address = restaurant.Address,
                Gstin = context.Template.Fields.ShowGstin ? restaurant.Gstin : null,
                CustomerName = context.CustomerName,
                OrderType = context.OrderType ?? "DineIn",
                CashierName = context.CashierName ?? "biller",
                BillNumber = context.BillNumber,
                TokenNumber = context.TokenNumber,
                InvoiceDate = context.InvoiceDate,
                TaxSnapshot = context.TaxSnapshot,
                PaperWidthMm = context.Template.PaperWidthMm,
                ShowTaxBreakdown = context.Template.Fields.ShowTaxBreakup,
                FooterText = footer,
            });
        }

        return BuildA4StylePreview(context);
    }

    private static string BuildA4StylePreview(InvoiceRenderContext context)
    {
        var display = GstInvoiceDisplayBuilder.Build(
            context.TaxSnapshot,
            context.Template.ToDisplayPreferences());

        var width = context.Template.PaperWidthMm switch
        {
            <= 58 => 32,
            <= 80 => 42,
            _ => 72,
        };

        var lines = new List<string>();
        AppendCentered(lines, display.Title, width);
        AppendCentered(lines, context.Template.Restaurant.LegalName, width);

        if (display.ShowGstin && !string.IsNullOrWhiteSpace(display.Gstin))
        {
            lines.Add($"{display.Labels.Gstin}: {display.Gstin}");
        }

        lines.Add($"{display.Labels.BillNumber}: {context.BillNumber}");
        if (!string.IsNullOrWhiteSpace(context.TokenNumber))
        {
            lines.Add($"{display.Labels.TokenNumber}: {context.TokenNumber}");
        }

        lines.Add(new string('-', width));
        foreach (var line in display.Lines)
        {
            lines.Add(Truncate(line.ProductName, width - 10));
            var hsn = display.ShowHsnColumn ? line.HsnSac : null;
            if (!string.IsNullOrWhiteSpace(hsn))
            {
                lines.Add($"{display.Labels.Hsn}: {hsn}");
            }

            lines.Add($"{line.Quantity} x {line.UnitPrice:0.00} = {line.LineTotal:0.00}");
        }

        lines.Add(new string('-', width));
        lines.Add(Pad(display.Labels.Subtotal, display.Subtotal, width));
        if (display.Discount > 0)
        {
            lines.Add(Pad(display.Labels.Discount, display.Discount, width));
        }

        if (display.ShowCgst && display.CgstTotal > 0)
        {
            lines.Add(Pad(display.Labels.Cgst, display.CgstTotal, width));
        }

        if (display.ShowSgst && display.SgstTotal > 0)
        {
            lines.Add(Pad(display.Labels.Sgst, display.SgstTotal, width));
        }

        if (display.ShowIgst && display.IgstTotal > 0)
        {
            lines.Add(Pad(display.Labels.Igst, display.IgstTotal, width));
        }

        if (display.ShowCess && display.CessTotal > 0)
        {
            lines.Add(Pad(display.Labels.Cess, display.CessTotal, width));
        }

        lines.Add(Pad(display.Labels.GrandTotal, display.GrandTotal, width));

        if (context.Template.Fields.ShowQrCode && context.Template.Qr.Enabled)
        {
            lines.Add("[QR]");
        }

        if (!string.IsNullOrWhiteSpace(context.Template.Footer.CustomText))
        {
            AppendCentered(lines, context.Template.Footer.CustomText!, width);
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static void AppendCentered(List<string> lines, string text, int width)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        lines.Add(Center(text, width));
    }

    private static string Pad(string label, decimal amount, int width)
    {
        var right = amount.ToString("0.00");
        var spaces = Math.Max(1, width - label.Length - right.Length);
        return label + new string(' ', spaces) + right;
    }

    private static string Center(string text, int width)
    {
        if (text.Length >= width)
        {
            return Truncate(text, width);
        }

        var pad = (width - text.Length) / 2;
        return new string(' ', pad) + text;
    }

    private static string Truncate(string value, int width) =>
        value.Length <= width ? value : value[..Math.Max(0, width - 1)] + "…";
}