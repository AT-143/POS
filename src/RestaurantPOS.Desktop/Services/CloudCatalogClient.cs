using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ICloudCatalogClient
{
    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(
        bool includeUnavailable = false,
        IReadOnlyList<CategoryItem>? categoriesCache = null,
        CancellationToken cancellationToken = default);

    Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<CategoryItem> AddCategoryAsync(string name, Guid? preferredCategoryId, CancellationToken cancellationToken = default);

    Task<CategoryItem> UpdateCategoryAsync(
        Guid categoryId,
        string name,
        int? sortOrder = null,
        CancellationToken cancellationToken = default);

    Task<CategoryItem> UpdateCategoryAsync(
        Guid categoryId,
        string name,
        int? sortOrder,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<CategoryItem> SetCategoryActiveAsync(Guid categoryId, bool isActive, CancellationToken cancellationToken = default);

    /// <summary>Sets cloud category active flag; returns true when applied or already absent on server.</summary>
    Task<bool> TrySetCategoryActiveOnCloudAsync(
        Guid categoryId,
        string name,
        int sortOrder,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        CancellationToken cancellationToken = default);

    Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        Guid? preferredProductId,
        CancellationToken cancellationToken = default);

    Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        Guid? preferredProductId,
        string? categoryName,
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

    Task<ProductItem> UpdateProductAsync(
        Guid productId,
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        bool isAvailable,
        string? categoryName,
        CancellationToken cancellationToken = default);

    Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default);

    Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default);
}

public sealed class CloudCatalogClient(IHttpClientFactory httpClientFactory, IApiSession session) : ICloudCatalogClient
{
    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", cancellationToken)
            .ConfigureAwait(false) ?? [];
        return categories
            .Select(dto => new CategoryItem
            {
                Id = dto.Id,
                Name = dto.Name,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive,
            })
            .OrderBy(item => item.SortOrder)
            .ToList();
    }

    public Task<IReadOnlyList<ProductItem>> GetProductsAsync(
        bool includeUnavailable = false,
        CancellationToken cancellationToken = default) =>
        GetProductsAsync(includeUnavailable, null, cancellationToken);

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(
        bool includeUnavailable,
        IReadOnlyList<CategoryItem>? categoriesCache,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/v1/products", cancellationToken)
            .ConfigureAwait(false) ?? [];
        var categories = categoriesCache ?? await GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        var categoryLookup = categories.ToDictionary(category => category.Id, category => category.Name);

        var activeCategoryIds = categories.Where(category => category.IsActive).Select(category => category.Id).ToHashSet();
        return products
            .Where(product => includeUnavailable || (product.IsActive && activeCategoryIds.Contains(product.CategoryId)))
            .Select(product => MapProduct(product, categoryLookup.GetValueOrDefault(product.CategoryId, "Menu")))
            .OrderBy(product => product.CategoryName)
            .ThenBy(product => product.Name)
            .ToList();
    }

    public Task<CategoryItem> AddCategoryAsync(string name, CancellationToken cancellationToken = default) =>
        AddCategoryAsync(name, null, cancellationToken);

    public async Task<CategoryItem> AddCategoryAsync(
        string name,
        Guid? preferredCategoryId,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var trimmed = name.Trim();
        var response = await client.PostAsJsonAsync(
                "/api/v1/categories",
                new CreateCategoryRequest(trimmed, 0, preferredCategoryId),
                cancellationToken)
            .ConfigureAwait(false);
        if (response.StatusCode is HttpStatusCode.Conflict)
        {
            return await ResolveActiveCategoryByNameAsync(trimmed, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException(
                    $"Category “{trimmed}” already exists in Neon but could not be resolved.");
        }

        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Empty category response.");
        return MapCategory(dto);
    }

    public Task<CategoryItem> UpdateCategoryAsync(
        Guid categoryId,
        string name,
        CancellationToken cancellationToken = default) =>
        UpdateCategoryAsync(categoryId, name, null, cancellationToken);

    public Task<CategoryItem> UpdateCategoryAsync(
        Guid categoryId,
        string name,
        int? sortOrder,
        CancellationToken cancellationToken = default) =>
        UpdateCategoryAsync(categoryId, name, sortOrder, true, cancellationToken);

    public async Task<CategoryItem> UpdateCategoryAsync(
        Guid categoryId,
        string name,
        int? sortOrder,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var existing = (await GetCategoriesAsync(cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(category => category.Id == categoryId)
            ?? throw new InvalidOperationException("Category not found.");
        var resolvedSort = sortOrder ?? existing.SortOrder;

        var trimmed = name.Trim();
        var response = await client.PutAsJsonAsync(
                $"/api/v1/categories/{categoryId}",
                new UpdateCategoryRequest(trimmed, resolvedSort, isActive),
                cancellationToken)
            .ConfigureAwait(false);
        if (response.StatusCode is HttpStatusCode.Conflict)
        {
            if (!isActive)
            {
                var softDeactivate = await client.PutAsJsonAsync(
                        $"/api/v1/categories/{categoryId}",
                        new UpdateCategoryRequest(trimmed, resolvedSort, false),
                        cancellationToken)
                    .ConfigureAwait(false);
                if (softDeactivate.IsSuccessStatusCode)
                {
                    var deactivated = await softDeactivate.Content.ReadFromJsonAsync<CategoryDto>(cancellationToken)
                        .ConfigureAwait(false);
                    if (deactivated is not null)
                    {
                        return MapCategory(deactivated);
                    }
                }
            }

            var byName = await ResolveActiveCategoryByNameAsync(trimmed, cancellationToken).ConfigureAwait(false);
            if (byName is not null && byName.Id != categoryId)
            {
                return byName;
            }
        }

        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Empty category response.");
        return MapCategory(dto);
    }

    public async Task<CategoryItem> SetCategoryActiveAsync(
        Guid categoryId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var existing = (await GetCategoriesAsync(cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(category => category.Id == categoryId)
            ?? throw new InvalidOperationException("Category not found.");
        return await UpdateCategoryAsync(
                categoryId,
                existing.Name,
                existing.SortOrder,
                isActive,
                cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> TrySetCategoryActiveOnCloudAsync(
        Guid categoryId,
        string name,
        int sortOrder,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PutAsJsonAsync(
                $"/api/v1/categories/{categoryId}",
                new UpdateCategoryRequest(name.Trim(), sortOrder, isActive),
                cancellationToken)
            .ConfigureAwait(false);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Conflict)
        {
            return true;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        CancellationToken cancellationToken = default) =>
        AddProductAsync(categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, null, cancellationToken);

    public Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        Guid? preferredProductId,
        CancellationToken cancellationToken = default) =>
        AddProductAsync(categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, preferredProductId, null, cancellationToken);

    public async Task<ProductItem> AddProductAsync(
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        Guid? preferredProductId,
        string? categoryName,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync(
                "/api/v1/products",
                new CreateProductRequest(
                    categoryId,
                    null,
                    name.Trim(),
                    sku,
                    null,
                    takeawayUnitPrice,
                    dineInUnitPrice,
                    takeawayUnitPrice,
                    preferredProductId),
                cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Empty product response.");
        return MapProduct(dto, categoryName ?? "Menu");
    }

    public Task<ProductItem> UpdateProductAsync(
        Guid productId,
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        bool isAvailable,
        CancellationToken cancellationToken = default) =>
        UpdateProductAsync(productId, categoryId, name, sku, dineInUnitPrice, takeawayUnitPrice, isAvailable, null, cancellationToken);

    public async Task<ProductItem> UpdateProductAsync(
        Guid productId,
        Guid categoryId,
        string name,
        string? sku,
        decimal dineInUnitPrice,
        decimal takeawayUnitPrice,
        bool isAvailable,
        string? categoryName,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.PutAsJsonAsync(
                $"/api/v1/products/{productId}",
                new UpdateProductRequest(
                    categoryId,
                    null,
                    name.Trim(),
                    sku,
                    takeawayUnitPrice,
                    isAvailable,
                    dineInUnitPrice,
                    takeawayUnitPrice),
                cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Empty product response.");
        return MapProduct(dto, categoryName ?? "Menu");
    }

    public async Task SetProductAvailabilityAsync(Guid productId, bool isAvailable, CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync(includeUnavailable: true, categoriesCache: null, cancellationToken)
            .ConfigureAwait(false);
        var product = products.FirstOrDefault(item => item.Id == productId)
            ?? throw new InvalidOperationException("Product not found.");
        await UpdateProductAsync(
            productId,
            product.CategoryId,
            product.Name,
            product.Sku,
            product.DineInUnitPrice,
            product.TakeawayUnitPrice,
            isAvailable,
            product.CategoryName,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var response = await client.DeleteAsync($"/api/v1/products/{productId}", cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private HttpClient CreateClient()
    {
        if (!session.IsAuthenticated)
        {
            throw new InvalidOperationException("Sign in to use cloud menu.");
        }

        var client = httpClientFactory.CreateClient("CloudApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }

    private static CategoryItem MapCategory(CategoryDto dto) =>
        new()
        {
            Id = dto.Id,
            Name = dto.Name,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
        };

    private async Task<CategoryItem?> ResolveActiveCategoryByNameAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var categories = await GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        return categories.FirstOrDefault(category =>
            category.IsActive
            && string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private static ProductItem MapProduct(ProductDto dto, string categoryName) =>
        new()
        {
            Id = dto.Id,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Sku = dto.Sku,
            DineInUnitPrice = dto.DineInBasePrice,
            TakeawayUnitPrice = dto.TakeawayBasePrice,
            UnitPrice = dto.TakeawayBasePrice,
            CategoryName = categoryName,
            IsAvailable = dto.IsActive,
            TaxProfile = CatalogTaxMapper.FromDto(dto),
        };
}