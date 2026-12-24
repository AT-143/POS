using System.Net.Http.Json;
using RestaurantPOS.Contracts.Health;

namespace RestaurantPOS.Client.Services;

public interface IMobileApiHealthService
{
    Task<bool> AreBothApisHealthyAsync(CancellationToken cancellationToken = default);
}

public sealed class MobileApiHealthService(IHttpClientFactory httpClientFactory) : IMobileApiHealthService
{
    public async Task<bool> AreBothApisHealthyAsync(CancellationToken cancellationToken = default)
    {
        var branch = await PingAsync("BranchApi", cancellationToken).ConfigureAwait(false);
        var cloud = await PingAsync("CloudApi", cancellationToken).ConfigureAwait(false);
        return branch && cloud;
    }

    private async Task<bool> PingAsync(string clientName, CancellationToken cancellationToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient(clientName);
            var health = await client.GetFromJsonAsync<HealthResponse>("/health", cancellationToken).ConfigureAwait(false);
            return string.Equals(health?.Status, "Healthy", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}