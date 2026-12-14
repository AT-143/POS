using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Gst;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchBillingClient
{
    Task<FinalizeBillResponse?> FinalizeAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default);
}

public sealed class BranchBillingClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchBillingClient
{
    public async Task<FinalizeBillResponse?> FinalizeAsync(FinalizeBillRequest request, CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return null;
        }

        var client = httpClientFactory.CreateClient("BranchApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        var response = await client.PostAsJsonAsync("/api/v1/bills/finalize", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FinalizeBillResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }
}