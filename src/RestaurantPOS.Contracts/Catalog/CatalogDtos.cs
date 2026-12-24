namespace RestaurantPOS.Contracts.Catalog;

public sealed record CategoryDto(Guid Id, string Name, int SortOrder, bool IsActive);

public sealed record CreateCategoryRequest(string Name, int SortOrder, Guid? Id = null);

public sealed record UpdateCategoryRequest(string Name, int SortOrder, bool IsActive);

public sealed record ProductDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    string? Sku,
    decimal BasePrice,
    decimal DineInBasePrice,
    decimal TakeawayBasePrice,
    bool IsActive,
    Guid? TaxClassificationId,
    string? HsnSac,
    string? TaxClassificationCode,
    string? SupplyCategory,
    decimal CgstRate,
    decimal SgstRate,
    decimal IgstRate,
    decimal CessRate,
    bool IsTaxInclusive);

public sealed record CreateProductRequest(
    Guid CategoryId,
    Guid? TaxClassificationId,
    string Name,
    string? Sku,
    string? HsnSac,
    decimal BasePrice,
    decimal? DineInBasePrice = null,
    decimal? TakeawayBasePrice = null,
    Guid? Id = null);

public sealed record UpdateProductRequest(
    Guid CategoryId,
    Guid? TaxClassificationId,
    string Name,
    string? Sku,
    decimal BasePrice,
    bool IsActive,
    decimal? DineInBasePrice = null,
    decimal? TakeawayBasePrice = null);

public sealed record BillSummaryDto(
    Guid Id,
    string BillNumber,
    string? TokenNumber,
    decimal GrandTotal,
    string PaymentMethod,
    DateTimeOffset? FinalizedAtUtc);

/// <summary>Enough data to render a thermal/GST bill preview on any terminal (from Neon).</summary>
public sealed record BillDetailDto(
    Guid Id,
    string BillNumber,
    string? TokenNumber,
    decimal GrandTotal,
    string PaymentMethod,
    DateTimeOffset? FinalizedAtUtc,
    string TaxSnapshotJson,
    string? InvoiceTemplateSnapshotJson);