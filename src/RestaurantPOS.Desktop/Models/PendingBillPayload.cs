namespace RestaurantPOS.Desktop.Models;

public sealed class PendingBillPayload
{
    public string BillNumber { get; init; } = string.Empty;

    public string? TokenNumber { get; init; }

    public string PaymentMethod { get; init; } = "Cash";

    public decimal GrandTotal { get; init; }

    public string TaxSnapshotJson { get; init; } = "{}";

    public string DocumentType { get; init; } = string.Empty;

    public string? CustomerName { get; init; }

    public string? CustomerPhone { get; init; }

    public decimal DiscountAmount { get; init; }

    public List<CartLineItem> Lines { get; init; } = [];
}