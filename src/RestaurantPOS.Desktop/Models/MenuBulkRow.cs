namespace RestaurantPOS.Desktop.Models;

public sealed class MenuBulkRow
{
    public int SourceRow { get; init; }

    public Guid? ItemId { get; init; }

    public string CategoryName { get; init; } = string.Empty;

    public string ItemName { get; init; } = string.Empty;

    public string? Sku { get; init; }

    public decimal Price { get; init; }

    public decimal? DineInPrice { get; init; }

    public decimal? TakeawayPrice { get; init; }

    public bool ShowOnMenu { get; init; } = true;
}