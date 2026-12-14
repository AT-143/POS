using RestaurantPOS.Gst;

namespace RestaurantPOS.Invoicing.Templates;

public sealed class InvoiceTemplateDefinition
{
    public int SchemaVersion { get; set; } = 1;

    public string Name { get; set; } = "Default";

    public int TemplateVersion { get; set; } = 1;

    public InvoiceLayoutKind LayoutKind { get; set; } = InvoiceLayoutKind.Thermal80;

    public int PaperWidthMm { get; set; } = 80;

    public InvoiceMarginSettings Margins { get; set; } = new();

    public RestaurantDetailsSettings Restaurant { get; set; } = new();

    public InvoiceTitleSettings Title { get; set; } = new();

    public InvoiceLabelSettings Labels { get; set; } = new();

    public InvoiceFieldVisibility Fields { get; set; } = new();

    public InvoiceTypographySettings Typography { get; set; } = new();

    public InvoiceHeaderFooterSettings Header { get; set; } = new();

    public InvoiceHeaderFooterSettings Footer { get; set; } = new();

    public InvoiceQrSettings Qr { get; set; } = new();

    public GstInvoiceDisplayPreferences ToDisplayPreferences()
    {
        var isBillOfSupply = Fields.ForceBillOfSupplyTitle;
        return new GstInvoiceDisplayPreferences
        {
            InvoiceTitle = Title.Text,
            ShowGstin = Fields.ShowGstin,
            ShowHsnColumn = Fields.ShowHsnSac,
            ShowTaxBreakup = Fields.ShowTaxBreakup && !isBillOfSupply,
            ShowCgstColumn = Fields.ShowCgst,
            ShowSgstColumn = Fields.ShowSgst,
            ShowIgstColumn = Fields.ShowIgst,
            ShowCessColumn = Fields.ShowCess,
            Labels = new GstInvoiceLabelSet
            {
                BillNumber = Labels.BillNumber,
                TokenNumber = Labels.TokenNumber,
                Gstin = Labels.Gstin,
                Hsn = Labels.HsnSac,
                Cgst = Labels.Cgst,
                Sgst = Labels.Sgst,
                Igst = Labels.Igst,
                Cess = Labels.Cess,
                Subtotal = Labels.Subtotal,
                Discount = Labels.Discount,
                GrandTotal = Labels.GrandTotal,
            },
        };
    }

    public static InvoiceTemplateDefinition CreateDefault(InvoiceLayoutKind layout) =>
        layout switch
        {
            InvoiceLayoutKind.Thermal58 => CreateThermalDefault(58),
            InvoiceLayoutKind.A4 => CreateA4Default(),
            _ => CreateThermalDefault(80),
        };

    private static InvoiceTemplateDefinition CreateThermalDefault(int widthMm) => new()
    {
        Name = $"Thermal {widthMm}mm",
        LayoutKind = widthMm == 58 ? InvoiceLayoutKind.Thermal58 : InvoiceLayoutKind.Thermal80,
        PaperWidthMm = widthMm,
        Typography = new InvoiceTypographySettings { BodyFontSizePt = widthMm == 58 ? 8 : 9, TitleFontSizePt = widthMm == 58 ? 11 : 12 },
    };

    private static InvoiceTemplateDefinition CreateA4Default() => new()
    {
        Name = "A4 Tax Invoice",
        LayoutKind = InvoiceLayoutKind.A4,
        PaperWidthMm = 210,
        Typography = new InvoiceTypographySettings { BodyFontSizePt = 10, TitleFontSizePt = 16 },
        Margins = new InvoiceMarginSettings { LeftMm = 15, RightMm = 15, TopMm = 15, BottomMm = 15 },
    };
}