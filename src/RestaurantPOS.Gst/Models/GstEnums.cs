namespace RestaurantPOS.Gst.Models;

public enum GstRegistrationStatus
{
    Unregistered = 0,
    Composition = 1,
    Regular = 2,
}

public enum GstTaxRegime
{
    Regular = 0,
    Composition = 1,
}

public enum GstSupplyCategory
{
    Taxable = 0,
    Exempt = 1,
    NilRated = 2,
    ZeroRated = 3,
}

public enum GstInvoiceDocumentType
{
    TaxInvoice = 0,
    BillOfSupply = 1,
}

public enum GstJurisdictionMode
{
    IntraState = 0,
    InterState = 1,
}

public enum GstRoundingMode
{
    /// <summary>Round each line tax to 2 decimals, then sum.</summary>
    PerLine = 0,

    /// <summary>Sum unrounded line taxes then round invoice tax total.</summary>
    InvoiceTotal = 1,
}