namespace RestaurantPOS.Gst.Models;

/// <summary>Legal product tax classification — independent of invoice display toggles.</summary>
public sealed class GstProductTaxProfile
{
    public Guid ClassificationId { get; init; }

    public string ClassificationCode { get; init; } = string.Empty;

    public GstSupplyCategory SupplyCategory { get; init; } = GstSupplyCategory.Taxable;

    public string? HsnSac { get; init; }

    public decimal CgstRate { get; init; }

    public decimal SgstRate { get; init; }

    public decimal IgstRate { get; init; }

    public decimal CessRate { get; init; }

    public bool IsInclusive { get; init; }

    public bool IsLegalClassificationLocked { get; init; } = true;
}