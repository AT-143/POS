namespace RestaurantPOS.Gst.Models;

public sealed class GstBillCalculationRequest
{
    public IReadOnlyList<GstBillLineInput> Lines { get; init; } = [];

    public decimal InvoiceDiscountAmount { get; init; }

    public GstBusinessSettings Business { get; init; } = new();

    public string PlaceOfSupplyStateCode { get; init; } = "27";

    public GstRoundingMode RoundingMode { get; init; } = GstRoundingMode.PerLine;
}