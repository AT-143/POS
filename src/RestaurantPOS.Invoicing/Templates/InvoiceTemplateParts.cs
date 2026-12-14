namespace RestaurantPOS.Invoicing.Templates;

public sealed class InvoiceMarginSettings
{
    public decimal LeftMm { get; set; } = 4;

    public decimal RightMm { get; set; } = 4;

    public decimal TopMm { get; set; } = 6;

    public decimal BottomMm { get; set; } = 6;
}

public sealed class RestaurantDetailsSettings
{
    public string LegalName { get; set; } = "Restaurant Name";

    public string? TradeName { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Gstin { get; set; }

    public string? LogoBase64 { get; set; }
}

public sealed class InvoiceTitleSettings
{
    public string Text { get; set; } = "Tax Invoice";

    public TextAlignmentKind Alignment { get; set; } = TextAlignmentKind.Center;

    public int FontSizePt { get; set; } = 12;
}

public sealed class InvoiceLabelSettings
{
    public string BillNumber { get; set; } = "Invoice No";

    public string TokenNumber { get; set; } = "Token";

    public string Gstin { get; set; } = "GSTIN";

    public string HsnSac { get; set; } = "HSN/SAC";

    public string Cgst { get; set; } = "CGST";

    public string Sgst { get; set; } = "SGST";

    public string Igst { get; set; } = "IGST";

    public string Cess { get; set; } = "Cess";

    public string Subtotal { get; set; } = "Subtotal";

    public string Discount { get; set; } = "Discount";

    public string GrandTotal { get; set; } = "Grand Total";
}

/// <summary>Display-only visibility — does not affect tax calculation.</summary>
public sealed class InvoiceFieldVisibility
{
    public bool ShowLogo { get; set; } = true;

    public bool ShowGstin { get; set; } = true;

    public bool ShowCustomer { get; set; } = true;

    public bool ShowHsnSac { get; set; } = true;

    public bool ShowTaxBreakup { get; set; } = true;

    public bool ShowCgst { get; set; } = true;

    public bool ShowSgst { get; set; } = true;

    public bool ShowIgst { get; set; } = true;

    public bool ShowCess { get; set; } = true;

    public bool ShowQrCode { get; set; } = true;

  public bool ForceBillOfSupplyTitle { get; set; }
}

public sealed class InvoiceTypographySettings
{
    public int BodyFontSizePt { get; set; } = 9;

    public int TitleFontSizePt { get; set; } = 12;
}

public sealed class InvoiceHeaderFooterSettings
{
    public string? CustomText { get; set; }

    public TextAlignmentKind Alignment { get; set; } = TextAlignmentKind.Center;
}

public sealed class InvoiceQrSettings
{
    public bool Enabled { get; set; } = true;

    public string PayloadTemplate { get; set; } = "{Gstin}|{BillNumber}|{GrandTotal}|{Date}";
}

public enum TextAlignmentKind
{
    Left = 0,
    Center = 1,
    Right = 2,
}