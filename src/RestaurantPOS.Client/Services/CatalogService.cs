using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Persistence;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Client.Services;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>Categories and products from the same API (cloud or branch) so category ids match.</summary>
    Task<(IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)> GetCatalogSnapshotAsync(
        CancellationToken cancellationToken = default);

    event EventHandler? CatalogRefreshed;
}

public sealed class CatalogService(
    IBranchPosApiClient branchApi,
    ICloudCatalogApiClient cloudCatalogApi,
    MobilePosDbContext db,
    IOptions<MobileClientOptions> options) : ICatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public event EventHandler? CatalogRefreshed;

    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await GetCatalogSnapshotInternalAsync(cancellationToken).ConfigureAwait(false);
        return snapshot.Categories;
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await GetCatalogSnapshotInternalAsync(cancellationToken).ConfigureAwait(false);
        return snapshot.Products;
    }

    public Task<(IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)> GetCatalogSnapshotAsync(
        CancellationToken cancellationToken = default) =>
        GetCatalogSnapshotInternalAsync(cancellationToken);

    public async Task RefreshFromBranchAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseSampleCatalog)
        {
            return;
        }

        _cachedSnapshot = null;
        _ = await GetCatalogSnapshotInternalAsync(cancellationToken, forceRefresh: true).ConfigureAwait(false);
        CatalogRefreshed?.Invoke(this, EventArgs.Empty);
    }

    private (IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)? _cachedSnapshot;
    private readonly SemaphoreSlim _loadGate = new(1, 1);

    private async Task<(IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)> GetCatalogSnapshotInternalAsync(
        CancellationToken cancellationToken = default,
        bool forceRefresh = false)
    {
        if (options.Value.UseSampleCatalog)
        {
            var categories = SampleCatalogService.GetCategories();
            var products = SampleCatalogService.GetProducts();
            await CacheCatalogAsync(categories, products, cancellationToken).ConfigureAwait(false);
            return (categories, products);
        }

        if (!forceRefresh && _cachedSnapshot is { } snapshot && snapshot.Categories.Count > 0 && snapshot.Products.Count > 0)
        {
            return snapshot;
        }

        await _loadGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!forceRefresh && _cachedSnapshot is { } hit && hit.Categories.Count > 0 && hit.Products.Count > 0)
            {
                return hit;
            }

            if (await TryLoadCloudBundleAsync(cancellationToken).ConfigureAwait(false) is { } cloud)
            {
                _cachedSnapshot = cloud;
                await CacheCatalogAsync(cloud.Categories, cloud.Products, cancellationToken).ConfigureAwait(false);
                return cloud;
            }

            if (await TryLoadBranchBundleAsync(cancellationToken).ConfigureAwait(false) is { } branch)
            {
                _cachedSnapshot = branch;
                await CacheCatalogAsync(branch.Categories, branch.Products, cancellationToken).ConfigureAwait(false);
                return branch;
            }

            var cached = (
                Categories: await ReadCachedCategoriesAsync(cancellationToken).ConfigureAwait(false),
                Products: await ReadCachedProductsAsync(cancellationToken).ConfigureAwait(false));
            _cachedSnapshot = cached;
            return cached;
        }
        finally
        {
            _loadGate.Release();
        }
    }

    private async Task<(IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)?> TryLoadCloudBundleAsync(
        CancellationToken cancellationToken)
    {
        if (!options.Value.PreferCloudCatalog)
        {
            return null;
        }

        try
        {
            var categories = await cloudCatalogApi.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            var products = await cloudCatalogApi.GetProductsAsync(cancellationToken).ConfigureAwait(false);
            if (categories.Count > 0 && products.Count > 0)
            {
                return (categories, products);
            }
        }
        catch
        {
            // try branch
        }

        return null;
    }

    private async Task<(IReadOnlyList<CategoryItem> Categories, IReadOnlyList<ProductItem> Products)?> TryLoadBranchBundleAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            var categories = await branchApi.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            var products = await branchApi.GetProductsAsync(cancellationToken).ConfigureAwait(false);
            if (categories.Count > 0 && products.Count > 0)
            {
                return (categories, products);
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    private async Task CacheCatalogAsync(
        IReadOnlyList<CategoryItem> categories,
        IReadOnlyList<ProductItem> products,
        CancellationToken cancellationToken)
    {
        await CacheCategoriesAsync(categories, cancellationToken).ConfigureAwait(false);
        await CacheProductsAsync(products, cancellationToken).ConfigureAwait(false);
    }

    private async Task CacheCategoriesAsync(IReadOnlyList<CategoryItem> categories, CancellationToken cancellationToken)
    {
        db.CachedCategories.RemoveRange(db.CachedCategories);
        foreach (var category in categories)
        {
            db.CachedCategories.Add(new CachedCategoryRecord
            {
                Id = category.Id,
                Name = category.Name,
                SortOrder = category.SortOrder,
            });
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task CacheProductsAsync(IReadOnlyList<ProductItem> products, CancellationToken cancellationToken)
    {
        db.CachedProducts.RemoveRange(db.CachedProducts);
        foreach (var product in products)
        {
            db.CachedProducts.Add(new CachedProductRecord
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Sku = product.Sku,
                UnitPrice = product.UnitPrice,
                CategoryName = product.CategoryName,
                TaxProfileJson = JsonSerializer.Serialize(product.TaxProfile, JsonOptions),
            });
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<CategoryItem>> ReadCachedCategoriesAsync(CancellationToken cancellationToken)
    {
        var records = await db.CachedCategories.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        return records
            .Select(record => new CategoryItem { Id = record.Id, Name = record.Name, SortOrder = record.SortOrder })
            .OrderBy(item => item.SortOrder)
            .ToList();
    }

    private async Task<IReadOnlyList<ProductItem>> ReadCachedProductsAsync(CancellationToken cancellationToken)
    {
        var records = await db.CachedProducts.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        return records.Select(record =>
        {
            GstProductTaxProfile? profile = null;
            if (!string.IsNullOrWhiteSpace(record.TaxProfileJson))
            {
                profile = JsonSerializer.Deserialize<GstProductTaxProfile>(record.TaxProfileJson, JsonOptions);
            }

            return new ProductItem
            {
                Id = record.Id,
                CategoryId = record.CategoryId,
                Name = record.Name,
                Sku = record.Sku,
                UnitPrice = record.UnitPrice,
                CategoryName = record.CategoryName,
                TaxProfile = profile ?? SampleGstCatalog.DefaultTaxProfile,
            };
        }).ToList();
    }
}