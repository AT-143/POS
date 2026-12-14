using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public sealed class CatalogService(
    IHttpClientFactory httpClientFactory,
    IApiSession session,
    IDbContextFactory<LocalPosDbContext> localDbFactory,
    ILocalCatalogRepository localCatalog,
    IOptions<DesktopOptions> options) : ICatalogService
{
    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseCloudMenuAndBills && session.IsAuthenticated)
        {
            await localCatalog.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);
            return await localCatalog.GetCategoriesAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        if (options.Value.UseSampleCatalog || !session.IsAuthenticated)
        {
            await localCatalog.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);
            return await localCatalog.GetCategoriesAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        try
        {
            var client = CreateClient();
            var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", cancellationToken)
                .ConfigureAwait(false) ?? [];

            var mapped = categories
                .Where(dto => dto.IsActive)
                .Select(dto => new CategoryItem
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    SortOrder = dto.SortOrder,
                    IsActive = dto.IsActive,
                })
                .OrderBy(item => item.SortOrder)
                .ToList();

            await CacheCategoriesAsync(mapped, cancellationToken).ConfigureAwait(false);
            return mapped;
        }
        catch
        {
            return await ReadCachedCategoriesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseCloudMenuAndBills && session.IsAuthenticated)
        {
            await localCatalog.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);
            return await localCatalog.GetProductsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        if (options.Value.UseSampleCatalog || !session.IsAuthenticated)
        {
            await localCatalog.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);
            return await localCatalog.GetProductsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        try
        {
            var client = CreateClient();
            var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/v1/products", cancellationToken)
                .ConfigureAwait(false) ?? [];

            var categories = await GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
            var categoryLookup = categories.ToDictionary(category => category.Id, category => category.Name);

            var mapped = products.Select(dto => new ProductItem
            {
                Id = dto.Id,
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Sku = dto.Sku,
                DineInUnitPrice = dto.BasePrice,
                TakeawayUnitPrice = dto.BasePrice,
                UnitPrice = dto.BasePrice,
                CategoryName = categoryLookup.GetValueOrDefault(dto.CategoryId, "Menu"),
                TaxProfile = CatalogTaxMapper.FromDto(dto),
            }).ToList();

            await CacheProductsAsync(mapped, cancellationToken).ConfigureAwait(false);
            return mapped;
        }
        catch
        {
            return await ReadCachedProductsAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("BranchApi");
        if (session.IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        return client;
    }

    private async Task CacheCategoriesAsync(IReadOnlyList<CategoryItem> categories, CancellationToken cancellationToken)
    {
        await using var localDb = await localDbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        localDb.CachedCategories.RemoveRange(localDb.CachedCategories);
        localDb.CachedCategories.AddRange(categories.Select(category => new CachedCategoryRecord
        {
            Id = category.Id,
            Name = category.Name,
            SortOrder = category.SortOrder,
            IsActive = category.IsActive,
        }));
        await localDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task CacheProductsAsync(IReadOnlyList<ProductItem> products, CancellationToken cancellationToken)
    {
        await using var localDb = await localDbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        localDb.CachedProducts.RemoveRange(localDb.CachedProducts);
        localDb.CachedProducts.AddRange(products.Select(product => new CachedProductRecord
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Sku = product.Sku,
            UnitPrice = product.TakeawayUnitPrice,
            DineInUnitPrice = product.DineInUnitPrice,
            TakeawayUnitPrice = product.TakeawayUnitPrice,
            CategoryName = product.CategoryName,
            IsAvailable = product.IsAvailable,
        }));
        await localDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<CategoryItem>> ReadCachedCategoriesAsync(CancellationToken cancellationToken)
    {
        await using var localDb = await localDbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        if (!await localDb.CachedCategories.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return SampleCatalogService.GetCategories();
        }

        return await localDb.CachedCategories
            .Where(record => record.IsActive)
            .OrderBy(record => record.SortOrder)
            .Select(record => new CategoryItem
            {
                Id = record.Id,
                Name = record.Name,
                SortOrder = record.SortOrder,
                IsActive = record.IsActive,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<ProductItem>> ReadCachedProductsAsync(CancellationToken cancellationToken)
    {
        await using var localDb = await localDbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        if (!await localDb.CachedProducts.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return SampleCatalogService.GetProducts();
        }

        return await localCatalog.GetProductsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}