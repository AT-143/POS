using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;

namespace RestaurantPOS.Client.Services;

public sealed class ConnectivityMonitorService(
    IBranchPosApiClient branchApi,
    ILocalOrderStore localOrderStore,
    IConnectionStatusService connectionStatus,
    ICatalogService catalogService,
    IOptions<MobileClientOptions> options) : IMobileBackgroundWorker
{
    public async Task StartAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var branchOnline = await branchApi.PingHealthAsync(stoppingToken).ConfigureAwait(false);
            var pending = await localOrderStore.GetPendingCountAsync(stoppingToken).ConfigureAwait(false);

            var indicator = branchOnline switch
            {
                false => ConnectionIndicatorState.BranchDisconnected,
                true when pending > 0 => ConnectionIndicatorState.CloudSyncPending,
                true => ConnectionIndicatorState.FullySynchronized,
            };

            connectionStatus.Update(indicator, pending);

            if (branchOnline && !options.Value.UseSampleCatalog)
            {
                try
                {
                    if (catalogService is CatalogService concrete)
                    {
                        await concrete.RefreshFromBranchAsync(stoppingToken).ConfigureAwait(false);
                    }
                }
                catch
                {
                    // ignore refresh errors; offline cache remains
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(options.Value.ConnectivityPollIntervalSeconds), stoppingToken).ConfigureAwait(false);
        }
    }
}