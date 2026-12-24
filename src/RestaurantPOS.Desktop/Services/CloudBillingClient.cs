using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Contracts.Gst;

namespace RestaurantPOS.Desktop.Services;

public interface ICloudBillingClient
{
    Task<FinalizeBillResponse?> FinalizeAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BillSummaryDto>> ListRecentBillsAsync(int take = 100, CancellationToken cancellationToken = default);

    Task<BillDetailDto?> GetBillDetailAsync(string billNumber, CancellationToken cancellationToken = default);
}

public sealed class CloudBillingClient(IHttpClientFactory httpClientFactory, IApiSession session) : ICloudBillingClient
{
    public async Task<FinalizeBillResponse?> FinalizeAsync(
        FinalizeBillRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return null;
        }

        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/bills/finalize", request, cancellationToken).ConfigureAwait(false);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<FinalizeBillResponse>(cancellationToken).ConfigureAwait(false);
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (body.Contains("already finalized", StringComparison.OrdinalIgnoreCase))
        {
            return new FinalizeBillResponse(
                Guid.Empty,
                request.BillNumber,
                0,
                0,
                string.Empty,
                "{}",
                null,
                null,
                "{}");
        }

        return null;
    }

    public async Task<IReadOnlyList<BillSummaryDto>> ListRecentBillsAsync(
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return [];
        }

        var client = CreateClient();
        var bills = await client.GetFromJsonAsync<List<BillSummaryDto>>($"/api/v1/bills?take={take}", cancellationToken)
            .ConfigureAwait(false);
        return bills ?? [];
    }

    public async Task<BillDetailDto?> GetBillDetailAsync(
        string billNumber,
        CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated || string.IsNullOrWhiteSpace(billNumber))
        {
            return null;
        }

        var client = CreateClient();
        var encoded = Uri.EscapeDataString(billNumber.Trim());
        var response = await client.GetAsync($"/api/v1/bills/{encoded}", cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<BillDetailDto>(cancellationToken).ConfigureAwait(false);
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("CloudApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        return client;
    }
}