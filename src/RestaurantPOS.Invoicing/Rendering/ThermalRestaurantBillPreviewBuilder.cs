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

        public string? PaymentMethod { get; init; }

        public decimal? CashReceived { get; init; }

        public decimal? ChangeReturned { get; init; }
    }

    public static string Build(Request request)
    {
        var width = ThermalPaperLayout.CharsPerLine(request.PaperWidthMm);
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
        lines.Add(FormatColumnHeader(width));
        foreach (var line in snapshot.Lines)
        {
            lines.AddRange(FormatItemRows(line.ProductName, line.Quantity, line.UnitPrice, line.LineTotal, width));
        }

        lines.Add(Rule(width));
        var totalQty = snapshot.Lines.Sum(line => line.Quantity);
        lines.Add($"**Total Qty: {FormatQuantity(totalQty)}**");
        var subTotal = request.ShowTaxBreakdown ? snapshot.TaxableValueTotal : snapshot.GrandTotal;
        lines.Add(PadAmount("Sub Total", subTotal, width, useRupee: true));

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
        if (snapshot.RoundOffAmount != 0)
        {
            lines.Add(PadAmount("Round off", snapshot.RoundOffAmount, width, useRupee: true));
        }

        lines.Add(BoldGrandTotal(snapshot.GrandTotal, width));
        AppendPaymentLines(lines, request, width);
        lines.Add(string.Empty);
        if (!string.IsNullOrWhiteSpace(request.FooterText))
        {
            lines.Add(Center($"**{request.FooterText.Trim()}**", width));
        }

        lines.Add(string.Empty);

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

    private static void AppendPaymentLines(List<string> lines, Request request, int width)
    {
        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
        {
            return;
        }

        lines.Add(string.Empty);
        lines.Add($"Payment: {request.PaymentMethod.Trim()}");
        if (!string.Equals(request.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (request.CashReceived is { } received)
        {
            lines.Add($"__Cash received: ₹ {received.ToString("0.00", CultureInfo.InvariantCulture)}__");
        }

        if (request.ChangeReturned is { } change && change > 0)
        {
            lines.Add($"__Change returned: ₹ {change.ToString("0.00", CultureInfo.InvariantCulture)}__");
        }
        else if (request.ChangeReturned is 0)
        {
            lines.Add("__Change returned: ₹ 0.00__");
        }

        _ = width;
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

    private static string FormatColumnHeader(int width)
    {
        var numbers = width <= 32
            ? $"{FormatHeaderCell("Qty.", 3)}{FormatHeaderCell("Price", 8)}{FormatHeaderCell("Amt", 9)}"
            : $"{FormatHeaderCell("Qty.", 4)}{FormatHeaderCell("Price", 10)}{FormatHeaderCell("Amount", 12)}";

        return PadLabelAndNumbers("Item", numbers, width);
    }

    private static string FormatHeaderCell(string label, int width) =>
        label.Length >= width ? label[..width] : label.PadLeft(width);

    private static IEnumerable<string> FormatItemRows(string name, decimal qty, decimal price, decimal amount, int width)
    {
        var itemName = string.IsNullOrWhiteSpace(name) ? "Item" : name.Trim();
        foreach (var nameLine in WrapWords(itemName, width))
        {
            yield return nameLine;
        }

        yield return FormatItemQtyPriceAmountLine(qty, price, amount, width);
    }

    private static string FormatItemQtyPriceAmountLine(decimal qty, decimal price, decimal amount, int width)
    {
        var qtyText = FormatQuantity(qty);
        var numbers = width <= 32
            ? $"{qtyText,3}{price,8:0.00}{amount,9:0.00}"
            : $"{qtyText,4}{price,10:0.00}{amount,12:0.00}";

        return numbers.PadLeft(width);
    }

    private static string PadLabelAndNumbers(string label, string numbers, int width)
    {
        var gap = width - label.Length - numbers.Length;
        if (gap < 1)
        {
            gap = 1;
        }

        return label + new string(' ', gap) + numbers;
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
            if (word.Length > width)
            {
                if (current.Length > 0)
                {
                    yield return current.ToString();
                    current.Clear();
                }

                for (var offset = 0; offset < word.Length; offset += width)
                {
                    yield return word.Substring(offset, Math.Min(width, word.Length - offset));
                }

                continue;
            }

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

    private static string PadAmount(string label, decimal? amount, int width, bool useRupee = false)
    {
        var right = amount.HasValue
            ? useRupee
                ? $"₹ {amount.Value.ToString("0.00", CultureInfo.InvariantCulture)}"
                : amount.Value.ToString("0.00", CultureInfo.InvariantCulture)
            : string.Empty;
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