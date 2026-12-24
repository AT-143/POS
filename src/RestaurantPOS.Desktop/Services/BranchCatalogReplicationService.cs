using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Domain.Constants;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchCatalogReplicationService
{
    Task ReplicateLocalMenuToBranchAsync(CancellationToken cancellationToken = default);
}

/// <summary>Pushes the counter PC menu (local/cloud sync) into branch SQLite so waiter apps on Branch API see the same items.</summary>
public sealed class BranchCatalogReplicationService(
    IHttpClientFactory httpClientFactory,
    IApiSession session,
    ILocalCatalogRepository localCatalog,
    IOptions<DesktopOptions> options,
    ILogger<BranchCatalogReplicationService> logger) : IBranchCatalogReplicationService
{
    public async Task ReplicateLocalMenuToBranchAsync(CancellationToken cancellationToken = default)
    {
        if (options.Value.UseSampleCatalog || !options.Value.UseCloudMenuAndBills)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(session.AccessToken))
        {
            return;
        }

        var client = httpClientFactory.CreateClient("BranchApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        List<CategoryDto> branchCategories;
        List<ProductDto> branchProducts;
        try
        {
            branchCategories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", cancellationToken)
                .ConfigureAwait(false) ?? [];
            branchProducts = await client.GetFromJsonAsync<List<ProductDto>>("/api/v1/products", cancellationToken)
                .ConfigureAwait(false) ?? [];
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Branch catalog replication skipped — branch API unreachable.");
            return;
        }

        var branchCategoryIds = branchCategories.Select(category => category.Id).ToHashSet();
        var branchProductIds = branchProducts.Select(product => product.Id).ToHashSet();

        var localCategories = await localCatalog.GetCategoriesAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var localProducts = await localCatalog.GetProductsAsync(includeUnavailable: true, cancellationToken).ConfigureAwait(false);

        if (localProducts.Count == 0)
        {
            return;
        }

        var categoriesUpserted = 0;
        foreach (var category in localCategories)
        {
            try
            {
                if (branchCategoryIds.Contains(category.Id))
                {
                    await client.PutAsJsonAsync(
                            $"/api/v1/categories/{category.Id}",
                            new UpdateCategoryRequest(category.Name, category.SortOrder, category.IsActive),
                            cancellationToken)
                        .ConfigureAwait(false);
                }
                else
                {
                    await client.PostAsJsonAsync(
                            "/api/v1/categories",
                            new CreateCategoryRequest(category.Name, category.SortOrder, category.Id),
                            cancellationToken)
                        .ConfigureAwait(false);
                    branchCategoryIds.Add(category.Id);
                }

                categoriesUpserted++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Branch category sync failed for {Name} ({Id}).", category.Name, category.Id);
            }
        }

        var productsUpserted = 0;
        foreach (var product in localProducts)
        {
            try
            {
                var taxId = product.TaxProfile.ClassificationId == Guid.Empty
                    ? SeedIds.TaxClassificationId
                    : product.TaxProfile.ClassificationId;
                var hsn = product.TaxProfile.HsnSac;
                var dineIn = product.DineInUnitPrice > 0 ? product.DineInUnitPrice : product.UnitPrice;
                var takeaway = product.TakeawayUnitPrice > 0 ? product.TakeawayUnitPrice : product.UnitPrice;

                if (branchProductIds.Contains(product.Id))
                {
                    await client.PutAsJsonAsync(
                            $"/api/v1/products/{product.Id}",
                            new UpdateProductRequest(
                                product.CategoryId,
                                taxId,
                                product.Name,
                                product.Sku,
                                takeaway,
                                product.IsAvailable,
                                dineIn,
                                takeaway),
                            cancellationToken)
                        .ConfigureAwait(false);
                }
                else
                {
                    await client.PostAsJsonAsync(
                            "/api/v1/products",
                            new CreateProductRequest(
                                product.CategoryId,
                                taxId,
                                product.Name,
                                product.Sku,
                                hsn,
                                takeaway,
                                dineIn,
                                takeaway,
                                product.Id),
                            cancellationToken)
                        .ConfigureAwait(false);
                    branchProductIds.Add(product.Id);
                }

                productsUpserted++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Branch product sync failed for {Name} ({Id}).", product.Name, product.Id);
            }
        }

        if (categoriesUpserted > 0 || productsUpserted > 0)
        {
            logger.LogInformation(
                "Replicated menu to branch API ({Categories} categories, {Products} products) for mobile/waiter.",
                categoriesUpserted,
                productsUpserted);
        }
    }
}