namespace RestaurantPOS.Gst.Models;

public sealed class GstBusinessSettings
{
    public GstRegistrationStatus RegistrationStatus { get; init; } = GstRegistrationStatus.Regular;

    public string? Gstin { get; init; }

    public GstTaxRegime TaxRegime { get; init; } = GstTaxRegime.Regular;

    public string BranchStateCode { get; init; } = "27";

    public bool DiscountAllocatesBeforeTax { get; init; } = true;
}