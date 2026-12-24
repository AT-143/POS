using System.Net.Http.Json;
using System.Net.NetworkInformation;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Health;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public sealed class ConnectivityMonitorService(
    IHttpClientFactory httpClientFactory,
    IAppStatusService appStatus,
    IApiSession apiSession,
    ILocalOrderStore localOrderStore,
    IOptions<DesktopOptions> options,
    ILogger<ConnectivityMonitorService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var networkOnline = NetworkInterface.GetIsNetworkAvailable();
                appStatus.SetNetworkStatus(networkOnline);

                // Embedded branch/cloud APIs run on localhost — check them even when Windows reports "offline".
                var branchOnline = await IsApiHealthyAsync("BranchApi", stoppingToken).ConfigureAwait(false);
                var cloudOnline = await IsApiHealthyAsync("CloudApi", stoppingToken).ConfigureAwait(false);

                appStatus.SetBranchServerStatus(branchOnline);
                appStatus.SetCloudServerStatus(cloudOnline);

                var pending = await localOrderStore.GetPendingCountAsync(stoppingToken).ConfigureAwait(false);
                if (!networkOnline)
                {
                    appStatus.SetCloudSyncStatus("Internet offline (local APIs may still run)", pending);
                }
                else if (pending > 0)
                {
                    var cloudSignInHint = NeonEnvFileLoader.UsesLocalDevelopmentDataStore
                        ? "signing in to local cloud API"
                        : "signing in to cloud";
                    var pendingLabel = options.Value.UseCloudMenuAndBills
                        && !options.Value.UseSampleCatalog
                        && cloudOnline
                        && !apiSession.IsAuthenticated
                        ? $"Pending upload ({pending}) — {cloudSignInHint}"
                        : $"Pending upload ({pending})";
                    appStatus.SetCloudSyncStatus(pendingLabel, pending);
                }
                else if (!cloudOnline && options.Value.DemoAutoSignIn)
                {
                    appStatus.SetCloudSyncStatus("Waiting for cloud API", pending);
                }
                else if (branchOnline && cloudOnline)
                {
                    appStatus.SetCloudSyncStatus(
                        options.Value.UseSampleCatalog ? "Sample catalog mode" : "Branch + cloud ready",
                        0);
                }
                else if (branchOnline)
                {
                    appStatus.SetCloudSyncStatus("Branch ready — cloud API starting", pending);
                }
                else
                {
                    appStatus.SetCloudSyncStatus("Waiting for branch server", pending);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Connectivity check failed; POS stays open in offline mode.");
                appStatus.SetBranchServerStatus(false);
                appStatus.SetCloudServerStatus(false);
                appStatus.SetCloudSyncStatus("Offline — local billing available", 0);
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<bool> IsApiHealthyAsync(string httpClientName, CancellationToken cancellationToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient(httpClientName);
            var health = await client.GetFromJsonAsync<HealthResponse>("/health", cancellationToken)
                .ConfigureAwait(false);
            return health?.Status == "Healthy";
        }
        catch
        {
            return false;
        }
    }
}