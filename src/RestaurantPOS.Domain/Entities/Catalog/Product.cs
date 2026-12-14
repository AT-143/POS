using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Catalog;

public sealed class Product : BranchScopedEntity
{
    public Guid CategoryId { get; set; }

    public Guid? TaxClassificationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Sku { get; set; }

    public string? HsnSac { get; set; }

    public decimal BasePrice { get; set; }

    public decimal DineInBasePrice { get; set; }

    public decimal TakeawayBasePrice { get; set; }

    /// <summary>Unit cost for margin / inventory consumption estimates.</summary>
    public decimal UnitCost { get; set; }

    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = null!;

    public TaxClassification? TaxClassification { get; set; }

    public ICollection<ProductVariant> Variants { get; set; } = [];
}