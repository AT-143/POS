using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Domain.Entities.Operations;

namespace RestaurantPOS.Client.Services;

public interface IBranchPosApiClient
{
    Task<bool> PingHealthAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DiningTableItem>> GetTablesAsync(CancellationToken cancellationToken = default);

    Task<KotSendResponse?> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default);

    Task<FinalizeBillResponse?> FinalizeBillAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KotTicketSummaryDto>> GetLiveKotAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrinterDto>> GetPrintersAsync(CancellationToken cancellationToken = default);
}

public sealed class BranchPosApiClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchPosApiClient
{
    private static readonly JsonSerializerOptions EntityJson = new(JsonSerializerDefaults.Web);

    public async Task<bool> PingHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient("BranchApi");
            var response = await client.GetAsync("/health", cancellationToken).ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<CategoryItem>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", cancellationToken)
            .ConfigureAwait(false) ?? [];

        return categories
            .Select(dto => new CategoryItem { Id = dto.Id, Name = dto.Name, SortOrder = dto.SortOrder })
            .OrderBy(item => item.SortOrder)
            .ToList();
    }

    public async Task<IReadOnlyList<ProductItem>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/v1/products", cancellationToken)
            .ConfigureAwait(false) ?? [];

        var categories = await GetCategoriesAsync(cancellationToken).ConfigureAwait(false);
        var lookup = categories.ToDictionary(category => category.Id, category => category.Name);

        return products.Select(dto => new ProductItem
        {
            Id = dto.Id,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Sku = dto.Sku,
            UnitPrice = dto.BasePrice,
            CategoryName = lookup.GetValueOrDefault(dto.CategoryId, "Menu"),
            TaxProfile = CatalogTaxMapper.FromDto(dto),
        }).ToList();
    }

    public async Task<IReadOnlyList<DiningTableItem>> GetTablesAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var tables = await client.GetFromJsonAsync<List<DiningTable>>("/api/v1/resources/tables", cancellationToken)
            .ConfigureAwait(false) ?? [];

        return tables
            .Where(table => table.IsActive)
            .Select(table => new DiningTableItem
            {
                Id = table.Id,
                Name = table.Name,
                Capacity = table.Capacity,
                IsActive = table.IsActive,
            })
            .OrderBy(table => table.Name)
            .ToList();
    }

    public async Task<KotSendResponse?> SendKotAsync(KotSendRequest request, CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var response = await client.PostAsJsonAsync("/api/v1/kot/send", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<KotSendResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<FinalizeBillResponse?> FinalizeBillAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var response = await client.PostAsJsonAsync("/api/v1/bills/finalize", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FinalizeBillResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<IReadOnlyList<KotTicketSummaryDto>> GetLiveKotAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var items = await client.GetFromJsonAsync<List<KotTicketSummaryDto>>("/api/v1/kot/live", cancellationToken)
            .ConfigureAwait(false);
        return items ?? [];
    }

    public async Task<IReadOnlyList<PrinterDto>> GetPrintersAsync(CancellationToken cancellationToken = default)
    {
        var client = CreateAuthorizedClient();
        var items = await client.GetFromJsonAsync<List<PrinterDto>>("/api/v1/printers", cancellationToken)
            .ConfigureAwait(false);
        return items ?? [];
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = httpClientFactory.CreateClient("BranchApi");
        if (session.IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        return client;
    }
}