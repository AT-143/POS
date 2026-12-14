using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Tenancy;

namespace RestaurantPOS.Client.Services;

public interface ITenancyApiClient
{
    Task<IReadOnlyList<BranchDto>> ListBranchesAsync(Guid organizationId, CancellationToken cancellationToken = default);
}

public sealed class TenancyApiClient(IHttpClientFactory httpClientFactory, IApiSession session) : ITenancyApiClient
{
    public async Task<IReadOnlyList<BranchDto>> ListBranchesAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        var client = CreateClient();
        var items = await client.GetFromJsonAsync<List<BranchDto>>($"/api/v1/branches?organizationId={organizationId}", cancellationToken)
            .ConfigureAwait(false);
        return items ?? [];
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("CloudApi");
        if (session.IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        return client;
    }
}