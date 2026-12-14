using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Gst;

/// <summary>Maps calculated tax to invoice display rows — hiding fields never changes calculated tax.</summary>
public static class GstInvoiceDisplayBuilder
{
    public static GstInvoiceDisplayModel Build(
        GstTaxSnapshot snapshot,
        GstInvoiceDisplayPreferences preferences)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(preferences);

        var showTaxBreakup = preferences.ShowTaxBreakup
            && snapshot.DocumentType is GstInvoiceDocumentType.TaxInvoice;

        return new GstInvoiceDisplayModel
        {
            Title = preferences.InvoiceTitle,
            DocumentType = snapshot.DocumentType,
            ShowGstin = preferences.ShowGstin,
            Gstin = snapshot.Gstin,
            ShowHsnColumn = preferences.ShowHsnColumn,
            ShowTaxColumns = showTaxBreakup && preferences.ShowCgstColumn,
            ShowCgst = showTaxBreakup && preferences.ShowCgstColumn,
            ShowSgst = showTaxBreakup && preferences.ShowSgstColumn,
            ShowIgst = showTaxBreakup && preferences.ShowIgstColumn,
            ShowCess = showTaxBreakup && preferences.ShowCessColumn,
            Labels = preferences.Labels,
            Subtotal = snapshot.SubtotalBeforeDiscount,
            Discount = snapshot.DiscountTotal,
            TaxableValue = snapshot.TaxableValueTotal,
            CgstTotal = snapshot.CgstTotal,
            SgstTotal = snapshot.SgstTotal,
            IgstTotal = snapshot.IgstTotal,
            CessTotal = snapshot.CessTotal,
            TaxTotal = snapshot.TaxTotal,
            GrandTotal = snapshot.GrandTotal,
            Lines = snapshot.Lines.Select(line => new GstInvoiceDisplayLine
            {
                ProductName = line.ProductName,
                HsnSac = preferences.ShowHsnColumn ? line.HsnSac : null,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                LineTotal = line.LineTotal,
                ShowTaxDetail = showTaxBreakup,
                CgstAmount = showTaxBreakup ? line.CgstAmount : null,
                SgstAmount = showTaxBreakup ? line.SgstAmount : null,
                IgstAmount = showTaxBreakup ? line.IgstAmount : null,
                CessAmount = showTaxBreakup && preferences.ShowCessColumn ? line.CessAmount : null,
                SupplyCategory = line.SupplyCategory,
            }).ToList(),
        };
    }
}

public sealed class GstInvoiceDisplayPreferences
{
    public string InvoiceTitle { get; init; } = "Tax Invoice";

    public bool ShowGstin { get; init; } = true;

    public bool ShowHsnColumn { get; init; } = true;

    public bool ShowTaxBreakup { get; init; } = true;

    public bool ShowCgstColumn { get; init; } = true;

    public bool ShowSgstColumn { get; init; } = true;

    public bool ShowIgstColumn { get; init; } = true;

    public bool ShowCessColumn { get; init; } = true;

    public GstInvoiceLabelSet Labels { get; init; } = new();
}

public sealed class GstInvoiceLabelSet
{
    public string BillNumber { get; init; } = "Invoice No";

    public string TokenNumber { get; init; } = "Token";

    public string Gstin { get; init; } = "GSTIN";

    public string Hsn { get; init; } = "HSN/SAC";

    public string Cgst { get; init; } = "CGST";

    public string Sgst { get; init; } = "SGST";

    public string Igst { get; init; } = "IGST";

    public string Cess { get; init; } = "Cess";

    public string Subtotal { get; init; } = "Subtotal";

    public string Discount { get; init; } = "Discount";

    public string GrandTotal { get; init; } = "Grand Total";
}

public sealed class GstInvoiceDisplayModel
{
    public string Title { get; init; } = string.Empty;

    public GstInvoiceDocumentType DocumentType { get; init; }

    public bool ShowGstin { get; init; }

    public string? Gstin { get; init; }

    public bool ShowHsnColumn { get; init; }

    public bool ShowTaxColumns { get; init; }

    public bool ShowCgst { get; init; }

    public bool ShowSgst { get; init; }

    public bool ShowIgst { get; init; }

    public bool ShowCess { get; init; }

    public GstInvoiceLabelSet Labels { get; init; } = new();

    public decimal Subtotal { get; init; }

    public decimal Discount { get; init; }

    public decimal TaxableValue { get; init; }

    public decimal CgstTotal { get; init; }

    public decimal SgstTotal { get; init; }

    public decimal IgstTotal { get; init; }

    public decimal CessTotal { get; init; }

    public decimal TaxTotal { get; init; }

    public decimal GrandTotal { get; init; }

    public IReadOnlyList<GstInvoiceDisplayLine> Lines { get; init; } = [];
}

public sealed class GstInvoiceDisplayLine
{
    public string ProductName { get; init; } = string.Empty;

    public string? HsnSac { get; init; }

    public decimal Quantity { get; init; }

    public decimal UnitPrice { get; init; }

    public decimal LineTotal { get; init; }

    public bool ShowTaxDetail { get; init; }

    public decimal? CgstAmount { get; init; }

    public decimal? SgstAmount { get; init; }

    public decimal? IgstAmount { get; init; }

    public decimal? CessAmount { get; init; }

    public GstSupplyCategory SupplyCategory { get; init; }
}