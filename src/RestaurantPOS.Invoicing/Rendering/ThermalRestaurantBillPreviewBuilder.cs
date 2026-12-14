using System.Globalization;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Invoicing.Rendering;

/// <summary>58/80mm restaurant bill layout with **bold** markers for WPF preview (Chittibabu-style).</summary>
public static class ThermalRestaurantBillPreviewBuilder
{
    public sealed class Request
    {
        public required string RestaurantName { get; init; }

        public string? Address { get; init; }

        public string? Gstin { get; init; }

        public string? CustomerName { get; init; }

        public required string OrderType { get; init; }

        public required string CashierName { get; init; }

        public required string BillNumber { get; init; }

        public string? TokenNumber { get; init; }

        public DateTimeOffset InvoiceDate { get; init; } = DateTimeOffset.Now;

        public required GstTaxSnapshot TaxSnapshot { get; init; }

        public int PaperWidthMm { get; init; } = 80;

        public bool ShowTaxBreakdown { get; init; } = true;

        public string FooterText { get; init; } = "Thanks & Visit Again";
    }

    public static string Build(Request request)
    {
        var width = request.PaperWidthMm <= 58 ? 32 : 42;
        var snapshot = request.TaxSnapshot;
        var lines = new List<string>();

        lines.Add(Center($"**{request.RestaurantName.Trim()}**", width));
        foreach (var addressLine in SplitAddressLines(request.Address))
        {
            lines.Add(Center(addressLine, width));
        }

        if (!string.IsNullOrWhiteSpace(request.Gstin))
        {
            lines.Add(Center($"GST IN: {request.Gstin.Trim()}", width));
        }

        lines.Add(string.Empty);
        lines.Add(string.IsNullOrWhiteSpace(request.CustomerName)
            ? "Name:"
            : $"Name: {request.CustomerName.Trim()}");
        lines.Add($"Date: {request.InvoiceDate:dd-MM-yy HH:mm}");
        lines.Add($"Order Type: {FormatOrderType(request.OrderType)}");
        lines.Add($"Cashier: {request.CashierName}");
        lines.Add($"Bill No.: {FormatBillNumber(request.BillNumber)}");
        if (!string.IsNullOrWhiteSpace(request.TokenNumber))
        {
            lines.Add($"**Token No.: {request.TokenNumber.Trim()}**");
        }

        lines.Add(Rule(width));
        lines.Add(FormatColumns("Item", "Qty.", "Price", "Amount", width));
        foreach (var line in snapshot.Lines)
        {
            lines.Add(FormatItemRow(line.ProductName, line.Quantity, line.UnitPrice, line.LineTotal, width));
        }

        lines.Add(Rule(width));
        var totalQty = snapshot.Lines.Sum(line => line.Quantity);
        lines.Add($"**Total Qty: {FormatQuantity(totalQty)}**");
        var subTotal = request.ShowTaxBreakdown ? snapshot.TaxableValueTotal : snapshot.GrandTotal;
        lines.Add(PadAmount("Sub Total", subTotal, width));

        if (request.ShowTaxBreakdown)
        {
            if (snapshot.CgstTotal > 0)
            {
                var rate = snapshot.Lines.FirstOrDefault(line => line.CgstRate > 0)?.CgstRate ?? 0;
                lines.Add(FormatGstRow("CGST", rate, snapshot.CgstTotal, width));
            }

            if (snapshot.SgstTotal > 0)
            {
                var rate = snapshot.Lines.FirstOrDefault(line => line.SgstRate > 0)?.SgstRate ?? 0;
                lines.Add(FormatGstRow("SGST", rate, snapshot.SgstTotal, width));
            }

            if (snapshot.IgstTotal > 0)
            {
                var rate = snapshot.Lines.FirstOrDefault(line => line.IgstRate > 0)?.IgstRate ?? 0;
                lines.Add(FormatGstRow("IGST", rate, snapshot.IgstTotal, width));
            }
        }

        lines.Add(Rule(width));
        lines.Add(BoldGrandTotal(snapshot.GrandTotal, width));
        lines.Add(string.Empty);
        if (!string.IsNullOrWhiteSpace(request.FooterText))
        {
            lines.Add(Center($"**{request.FooterText.Trim()}**", width));
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static IEnumerable<string> SplitAddressLines(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            yield break;
        }

        var parts = address.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length > 1)
        {
            foreach (var part in parts)
            {
                yield return part;
            }

            yield break;
        }

        yield return address.Trim();
    }

    private static string FormatOrderType(string orderType) =>
        orderType switch
        {
            "DineIn" or "Dining" => "Dine In",
            "Takeaway" => "Take Away",
            "Pickup" => "Pick Up",
            _ => orderType.Replace('_', ' ').Trim(),
        };

    private static string FormatBillNumber(string value)
    {
        var idx = value.LastIndexOf('-');
        if (idx >= 0 && idx < value.Length - 1)
        {
            var tail = value[(idx + 1)..];
            if (tail.All(char.IsDigit))
            {
                return tail.TrimStart('0').IfEmpty("0");
            }
        }

        return value.Trim();
    }

    private static string FormatQuantity(decimal qty) =>
        qty % 1 == 0 ? ((int)qty).ToString(CultureInfo.InvariantCulture) : qty.ToString("0.##", CultureInfo.InvariantCulture);

    private static string IfEmpty(this string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static string Rule(int width) => new('-', width);

    private static string FormatColumns(string col1, string col2, string col3, string col4, int width)
    {
        if (width <= 32)
        {
            return $"{Truncate(col1, 12),-12}{col2,4}{col3,7}{col4,8}";
        }

        return $"{Truncate(col1, 16),-16}{col2,5}{col3,9}{col4,11}";
    }

    private static string FormatItemRow(string name, decimal qty, decimal price, decimal amount, int width)
    {
        var qtyText = FormatQuantity(qty);
        if (width <= 32)
        {
            return $"{Truncate(name, 12),-12}{qtyText,4}{price,7:0.00}{amount,8:0.00}";
        }

        return $"{Truncate(name, 16),-16}{qtyText,5}{price,9:0.00}{amount,11:0.00}";
    }

    private static string FormatGstRow(string taxCode, decimal rate, decimal amount, int width)
    {
        var label = $"{taxCode}@{rate.ToString("0.#", CultureInfo.InvariantCulture)}";
        var rateText = $"{rate.ToString("0.#", CultureInfo.InvariantCulture)}%";
        var right = amount.ToString("0.00", CultureInfo.InvariantCulture);
        var middle = $"{label} {rateText}";
        var spaces = Math.Max(1, width - middle.Length - right.Length);
        return middle + new string(' ', spaces) + right;
    }

    private static string BoldGrandTotal(decimal grandTotal, int width)
    {
        const string label = "Grand Total";
        var right = $"₹ {grandTotal.ToString("0.00", CultureInfo.InvariantCulture)}";
        var budget = Math.Max(24, width - 2);
        var spaces = Math.Max(1, budget - label.Length - right.Length);
        return $"**{label}**{new string(' ', spaces)}**{right}**";
    }

    private static string PadAmount(string label, decimal? amount, int width)
    {
        var right = amount.HasValue ? amount.Value.ToString("0.00", CultureInfo.InvariantCulture) : string.Empty;
        var spaces = Math.Max(1, width - label.Length - right.Length);
        return label + new string(' ', spaces) + right;
    }

    private static string Center(string text, int width)
    {
        var plain = text.Replace("**", string.Empty, StringComparison.Ordinal);
        if (plain.Length >= width)
        {
            return Truncate(text, width);
        }

        var pad = (width - plain.Length) / 2;
        return new string(' ', pad) + text;
    }

    private static string Truncate(string value, int width) =>
        value.Length <= width ? value : value[..Math.Max(0, width - 3)] + "...";
}