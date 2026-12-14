namespace RestaurantPOS.Printing.Models;

public sealed class KotPrintDocument
{
    public string TicketNumber { get; init; } = string.Empty;

    public string OrderNumber { get; init; } = string.Empty;

    public string? TokenNumber { get; init; }

    public string KitchenStation { get; init; } = "Kitchen";

    public bool IsIncremental { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.Now;

    public IReadOnlyList<KotPrintLine> Lines { get; init; } = [];
}

public sealed class KotPrintLine
{
    public string ItemName { get; init; } = string.Empty;

    public decimal Quantity { get; init; }

    public string? Notes { get; init; }

    public bool IsCancelled { get; init; }

    public bool IsIncremental { get; init; }
}