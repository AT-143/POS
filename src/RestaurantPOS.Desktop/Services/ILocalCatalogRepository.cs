using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ILocalCatalogRepository
{
    event Action? CatalogChanged;

    Task EnsureSeededAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(bool includeUnavailable = false, CancellationToken cancellationToken = default);

    Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<CategoryItem> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default);

    /// <summary>Sets <see cref="CategoryItem.IsActive"/> to false. Fails when the category still has menu items.</summary>
    Task DeactivateCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);

    /// <summary>Merges duplicate active category names into one row per name (moves items, soft-deletes empties).</summary>
    Task<int> ConsolidateDuplicateCategoriesAsync(CancellationToken cancellationToken = default);

    Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        CancellationToken cancellationToken = default);

    Task<ProductItem> UpdateProductAsync(
        Guid productId,
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        bool isAvailable,
        CancellationToken cancellationToken = default);

    Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default);

    Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default);

    Task<MenuBulkImportResult> ApplyBulkMenuRowsAsync(
        IReadOnlyList<MenuBulkRow> rows,
        CancellationToken cancellationToken = default);

    /// <summary>Merge cloud menu into SQLite; rows listed in preserve sets are never removed.</summary>
    Task MergeCloudSnapshotAsync(
        IReadOnlyList<CategoryItem> categories,
        IReadOnlyList<ProductItem> products,
        IReadOnlyCollection<Guid> preserveCategoryIds,
        IReadOnlyCollection<Guid> preserveProductIds,
        CancellationToken cancellationToken = default);

    Task RemapCategoryIdAsync(Guid localCategoryId, Guid cloudCategoryId, CancellationToken cancellationToken = default);

    Task RemapProductIdAsync(Guid localProductId, Guid cloudProductId, CancellationToken cancellationToken = default);
}