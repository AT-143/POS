using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPOS.Contracts.Waiters;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchWaitersClient
{
    Task<IReadOnlyList<WaiterPresenceDto>?> ListPresenceAsync(CancellationToken cancellationToken = default);
}

public sealed class BranchWaitersClient(IHttpClientFactory httpClientFactory, IApiSession session) : IBranchWaitersClient
{
    public async Task<IReadOnlyList<WaiterPresenceDto>?> ListPresenceAsync(CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return null;
        }

        try
        {
            var client = httpClientFactory.CreateClient("BranchApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
            var response = await client.GetAsync("/api/v1/waiters/presence", cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<List<WaiterPresenceDto>>(cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }
}