using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Client.Models;

public sealed class CategoryItem
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int SortOrder { get; init; }
}

public sealed class ProductItem
{
    public Guid Id { get; init; }

    public Guid CategoryId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Sku { get; init; }

    public decimal UnitPrice { get; init; }

    public string CategoryName { get; init; } = string.Empty;

    public GstProductTaxProfile TaxProfile { get; init; } = SampleGstCatalog.DefaultTaxProfile;

    public string SearchKey => $"{Name} {Sku}".ToUpperInvariant();
}

public sealed class CartLineItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public Guid ProductId { get; init; }

    public Guid CategoryId { get; set; }

    public GstProductTaxProfile TaxProfile { get; set; } = SampleGstCatalog.DefaultTaxProfile;

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public decimal Quantity { get; set; } = 1;

    public string? Notes { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed class HeldOrderSnapshot
{
    public Guid Id { get; init; }

    public string Label { get; init; } = string.Empty;

    public DateTimeOffset HeldAtUtc { get; init; }

    public PosOrderType OrderType { get; init; }

    public string BillNumber { get; init; } = string.Empty;

    public string TokenNumber { get; init; } = string.Empty;

    public Guid? DiningTableId { get; init; }

    public string? DiningTableName { get; init; }

    public IReadOnlyList<CartLineItem> Lines { get; init; } = [];

    public string? CustomerName { get; init; }

    public string? CustomerPhone { get; init; }

    public decimal DiscountAmount { get; init; }
}

public sealed class DiningTableItem
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Capacity { get; init; }

    public bool IsActive { get; init; } = true;
}

public sealed class OrderHistoryEntry
{
    public Guid Id { get; init; }

    public string BillNumber { get; init; } = string.Empty;

    public string TokenNumber { get; init; } = string.Empty;

    public decimal GrandTotal { get; init; }

    public string PaymentMethod { get; init; } = string.Empty;

    public DateTimeOffset CompletedAtUtc { get; init; }

    public bool SyncedToBranch { get; init; }
}