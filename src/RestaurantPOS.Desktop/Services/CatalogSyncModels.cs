namespace RestaurantPOS.Desktop.Services;

public static class CatalogSyncOperations
{
    public const string CategoryAdd = "catalog.category.add";
    public const string CategoryUpdate = "catalog.category.update";
    public const string CategoryDeactivate = "catalog.category.deactivate";
    public const string ProductAdd = "catalog.product.add";
    public const string ProductUpdate = "catalog.product.update";
    public const string ProductAvailability = "catalog.product.availability";
    public const string ProductDelete = "catalog.product.delete";
}

public sealed record PendingCategoryAddPayload(Guid LocalCategoryId, string Name, int SortOrder);

public sealed record PendingCategoryUpdatePayload(Guid CategoryId, string Name);

public sealed record PendingCategoryDeactivatePayload(Guid CategoryId, string? Name = null, int? SortOrder = null);

public sealed record PendingProductAddPayload(
    Guid LocalProductId,
    Guid CategoryId,
    string Name,
    string? Sku,
    decimal DineInUnitPrice,
    decimal TakeawayUnitPrice);

public sealed record PendingProductUpdatePayload(
    Guid ProductId,
    Guid CategoryId,
    string Name,
    string? Sku,
    decimal DineInUnitPrice,
    decimal TakeawayUnitPrice,
    bool IsAvailable);

public sealed record PendingProductAvailabilityPayload(Guid ProductId, bool IsAvailable);

public sealed record PendingProductDeletePayload(Guid ProductId);