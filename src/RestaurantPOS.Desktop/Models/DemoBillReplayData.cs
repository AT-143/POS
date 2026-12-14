namespace RestaurantPOS.Desktop.Models;

public sealed class DemoBillReplayData
{
    public string BillNumber { get; init; } = string.Empty;

    public string? TokenNumber { get; init; }

    public string? CustomerName { get; init; }

    public string CashierName { get; init; } = string.Empty;

    public string OrderType { get; init; } = "Takeaway";

    public decimal DiscountAmount { get; init; }

    public List<CartLineItem> Lines { get; init; } = [];
}