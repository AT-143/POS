using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Catalog;

namespace RestaurantPOS.Client.Services;

public interface ICloudCatalogApiClient
{
    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudCatalogApiClient(IHttpClientFactory httpClientFactory, IApiSession session) : ICloudCatalogApiClient
{
    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", cancellationToken)
            .ConfigureAwait(false) ?? [];

        return categories
            .Where(dto => dto.IsActive)
            .Select(dto => new CategoryItem { Id = dto.Id, Name = dto.Name, SortOrder = dto.SortOrder })
            .OrderBy(item => item.SortOrder)
            .ToList();
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var categories = await GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        var activeCategoryIds = categories.Select(category => category.Id).ToHashSet();
        var lookup = categories.ToDictionary(category => category.Id, category => category.Name);

        var client = CreateClient();
        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/v1/products", cancellationToken)
            .ConfigureAwait(false) ?? [];

        return products
            .Where(dto => dto.IsActive && activeCategoryIds.Contains(dto.CategoryId))
            .Select(dto => new ProductItem
            {
                Id = dto.Id,
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Sku = dto.Sku,
                UnitPrice = dto.DineInBasePrice > 0 ? dto.DineInBasePrice : dto.BasePrice,
                CategoryName = lookup.GetValueOrDefault(dto.CategoryId, "Menu"),
                TaxProfile = CatalogTaxMapper.FromDto(dto),
            })
            .OrderBy(item => item.CategoryName)
            .ThenBy(item => item.Name)
            .ToList();
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("CloudApi");
        client.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(session.AccessToken)
            ? null
            : new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }
}