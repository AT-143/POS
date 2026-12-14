namespace RestaurantPOS.Desktop.Models;

public sealed class TableOrderLine
{
    public Guid ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public decimal UnitPrice { get; init; }

    public decimal Quantity { get; init; }

    public string? Notes { get; init; }
}

public sealed class TableOrderState
{
    public int TableNumber { get; init; }

    public string BillNumber { get; init; } = string.Empty;

    public string TokenNumber { get; init; } = string.Empty;

    public decimal DiscountAmount { get; init; }

    public bool IsGstEnabled { get; init; } = true;

    public IReadOnlyList<TableOrderLine> Lines { get; init; } = [];
}

public sealed class TableOrderSummary
{
    public int TableNumber { get; init; }

    public bool IsOccupied { get; init; }

    public int ItemCount { get; init; }

    public decimal GrandTotal { get; init; }

    public IReadOnlyList<string> ItemNames { get; init; } = [];
}