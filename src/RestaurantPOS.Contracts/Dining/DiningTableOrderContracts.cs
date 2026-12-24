namespace RestaurantPOS.Contracts.Dining;

public static class DiningTableConstants
{
    public const int TableCount = 8;
}

public sealed record DiningTableLineDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    decimal Quantity,
    string? Notes);

public sealed record DiningTableOrderDto(
    int TableNumber,
    string OrderType,
    string? BillNumber,
    string? TokenNumber,
    decimal DiscountAmount,
    bool IsGstEnabled,
    IReadOnlyList<DiningTableLineDto> Lines,
    DateTimeOffset UpdatedAtUtc);

public sealed record DiningTableSummaryDto(
    int TableNumber,
    bool IsOccupied,
    int ItemCount,
    decimal GrandTotal,
    IReadOnlyList<string> ItemNames,
    DateTimeOffset? UpdatedAtUtc);

public sealed record UpsertDiningTableOrderRequest(
    IReadOnlyList<DiningTableLineDto> Lines,
    bool Merge = false,
    decimal? DiscountAmount = null,
    bool? IsGstEnabled = null,
    string? BillNumber = null,
    string? TokenNumber = null);

public sealed record AddDiningTableLineRequest(
    Guid ProductId,
    decimal Quantity,
    string? Notes);