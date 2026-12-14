using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Catalog;

public sealed class Category : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid? KitchenStationId { get; set; }

    public Guid? PrinterId { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}