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

    event EventHandler? CatalogRefreshed;
}

public sealed class CatalogService(
    IBranchPosApiClient branchApi,
    MobilePosDbContext db,
    IOptions<MobileClientOptions> options) : ICatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public event EventHandler? CatalogRefreshed;

    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseSampleCatalog)
        {
            var sample = SampleCatalogService.GetCategories();
            await CacheCategoriesAsync(sample, cancellationToken).ConfigureAwait(false);
            return sample;
        }

        try
        {
            var mapped = await branchApi.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            if (mapped.Count > 0)
            {
                await CacheCategoriesAsync(mapped, cancellationToken).ConfigureAwait(false);
                return mapped;
            }
        }
        catch
        {
            // fall through to cache
        }

        return await ReadCachedCategoriesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseSampleCatalog)
        {
            var sample = SampleCatalogService.GetProducts();
            await CacheProductsAsync(sample, cancellationToken).ConfigureAwait(false);
            return sample;
        }

        try
        {
            var mapped = await branchApi.GetProductsAsync(cancellationToken).ConfigureAwait(false);
            if (mapped.Count > 0)
            {
                await CacheProductsAsync(mapped, cancellationToken).ConfigureAwait(false);
                return mapped;
            }
        }
        catch
        {
            // fall through
        }

        return await ReadCachedProductsAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RefreshFromBranchAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseSampleCatalog)
        {
            return;
        }

        var categories = await branchApi.GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        if (categories.Count > 0)
        {
            await CacheCategoriesAsync(categories, cancellationToken).ConfigureAwait(false);
        }

        var products = await branchApi.GetProductsAsync(cancellationToken).ConfigureAwait(false);
        if (products.Count > 0)
        {
            await CacheProductsAsync(products, cancellationToken).ConfigureAwait(false);
        }

        CatalogRefreshed?.Invoke(this, EventArgs.Empty);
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