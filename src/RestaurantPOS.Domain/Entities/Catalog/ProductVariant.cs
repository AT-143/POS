using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Catalog;

public sealed class ProductVariant : BranchScopedEntity
{
    public Guid ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal PriceDelta { get; set; }

    public bool IsActive { get; set; } = true;

    public Product Product { get; set; } = null!;
}