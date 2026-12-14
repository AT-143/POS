namespace RestaurantPOS.Domain.Enums;

/// <summary>Legal GST supply classification — not overridden by display or POS toggles.</summary>
public enum GstSupplyCategory
{
    Taxable = 0,
    Exempt = 1,
    NilRated = 2,
    ZeroRated = 3,
}