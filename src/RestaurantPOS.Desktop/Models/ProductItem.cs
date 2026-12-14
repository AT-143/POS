using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Models;

public sealed class ProductItem
{
    public Guid Id { get; init; }

    public Guid CategoryId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Sku { get; init; }

    public decimal DineInUnitPrice { get; init; }

    public decimal TakeawayUnitPrice { get; init; }

    /// <summary>Effective price shown on billing tiles (set from dine vs takeaway context).</summary>
    public decimal UnitPrice { get; init; }

    public string CategoryName { get; init; } = string.Empty;

    public bool IsAvailable { get; init; } = true;

    public GstProductTaxProfile TaxProfile { get; init; } = SampleGstCatalog.DefaultTaxProfile;

    public string SearchKey => $"{Name} {Sku}".Trim().ToUpperInvariant();

    public ProductItem WithBillingUnitPrice(bool useDineInPrice) =>
        new()
        {
            Id = Id,
            CategoryId = CategoryId,
            Name = Name,
            Sku = Sku,
            DineInUnitPrice = DineInUnitPrice,
            TakeawayUnitPrice = TakeawayUnitPrice,
            UnitPrice = MenuPricing.ResolveUnitPrice(this, useDineInPrice),
            CategoryName = CategoryName,
            IsAvailable = IsAvailable,
            TaxProfile = TaxProfile,
        };
}