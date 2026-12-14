using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class BillItem : BranchScopedEntity
{
    public Guid BillId { get; set; }

    public Guid ProductId { get; set; }

    public Guid? ProductVariantId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal LineTotal { get; set; }

    public Bill Bill { get; set; } = null!;
}