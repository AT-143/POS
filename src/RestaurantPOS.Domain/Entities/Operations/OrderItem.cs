using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Operations;

public sealed class OrderItem : BranchScopedEntity
{
    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public Guid? ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public string? Notes { get; set; }

    public Order Order { get; set; } = null!;
}