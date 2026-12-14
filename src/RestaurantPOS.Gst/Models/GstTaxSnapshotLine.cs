namespace RestaurantPOS.Gst.Models;

public sealed class GstTaxSnapshotLine
{
    public Guid LineId { get; init; }

    public Guid ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public string? HsnSac { get; init; }

    public string ClassificationCode { get; init; } = string.Empty;

    public GstSupplyCategory SupplyCategory { get; init; }

    public decimal Quantity { get; init; }

    public decimal UnitPrice { get; init; }

    public decimal GrossAmount { get; init; }

    public decimal DiscountShare { get; init; }

    public decimal TaxableValue { get; init; }

    public bool IsInclusive { get; init; }

    public decimal CgstRate { get; init; }

    public decimal SgstRate { get; init; }

    public decimal IgstRate { get; init; }

    public decimal CessRate { get; init; }

    public decimal CgstAmount { get; init; }

    public decimal SgstAmount { get; init; }

    public decimal IgstAmount { get; init; }

    public decimal CessAmount { get; init; }

    public decimal LineTaxTotal { get; init; }

    public decimal LineTotal { get; init; }
}