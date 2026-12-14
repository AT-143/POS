namespace RestaurantPOS.Gst.Models;

public sealed class GstBillLineInput
{
    public Guid LineId { get; init; } = Guid.NewGuid();

    public Guid ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public decimal Quantity { get; init; } = 1;

    public decimal UnitPrice { get; init; }

    public GstProductTaxProfile TaxProfile { get; init; } = new();
}