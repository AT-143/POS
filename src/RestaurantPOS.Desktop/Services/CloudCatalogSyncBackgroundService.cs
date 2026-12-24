using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Health;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

/// <summary>Pulls cloud menu into local SQLite and drains catalog upload queue when Cloud API is healthy.</summary>
public sealed class CloudCatalogSyncBackgroundService(
    IHttpClientFactory httpClientFactory,
    ICloudSessionBootstrap sessionBootstrap,
    ICloudCatalogSyncService catalogSync,
    ICloudBillSyncService billSync,
    IBranchKotSyncService kotSync,
    IBranchCatalogReplicationService branchCatalogReplication,
    ILocalOrderStore localOrderStore,
    IOptions<DesktopOptions> options,
    ILogger<CloudCatalogSyncBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan ReconcileCooldown = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan PullCooldown = TimeSpan.FromSeconds(55);
    private DateTimeOffset _lastReconcileUtc = DateTimeOffset.MinValue;
    private DateTimeOffset _lastPullUtc = DateTimeOffset.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeSpan.FromSeconds(20);
            try
            {
                var desktop = options.Value;
                if (desktop.UseCloudMenuAndBills
                    && !desktop.UseSampleCatalog
                    && await IsCloudHealthyAsync(stoppingToken).ConfigureAwait(false)
                    && await sessionBootstrap.EnsureSignedInAsync(stoppingToken).ConfigureAwait(false))
                {
                    await catalogSync.DrainPendingAsync(stoppingToken).ConfigureAwait(false);
                    await billSync.DrainPendingBillsAsync(stoppingToken).ConfigureAwait(false);
                    await kotSync.DrainPendingKotsAsync(stoppingToken).ConfigureAwait(false);

                    var pending = await localOrderStore.ListUnsyncedPendingAsync(stoppingToken).ConfigureAwait(false);
                    var hasCatalogPending = pending.Any(item =>
                        item.OperationType.StartsWith("catalog.", StringComparison.Ordinal));
                    var hasBillPending = pending.Any(item =>
                        item.OperationType == "bill.finalize");
                    var now = DateTimeOffset.UtcNow;
                    var shouldReconcile = hasCatalogPending
                        || now - _lastReconcileUtc >= ReconcileCooldown;
                    var shouldPull = !shouldReconcile
                        && !hasCatalogPending
                        && now - _lastPullUtc >= PullCooldown;

                    if (shouldReconcile)
                    {
                        await catalogSync.ReconcileLocalToCloudAsync(drainPendingFirst: false, stoppingToken)
                            .ConfigureAwait(false);
                        await branchCatalogReplication.ReplicateLocalMenuToBranchAsync(stoppingToken)
                            .ConfigureAwait(false);
                        _lastReconcileUtc = now;
                        _lastPullUtc = now;
                    }
                    else if (shouldPull)
                    {
                        await catalogSync.PullFromCloudAsync(stoppingToken).ConfigureAwait(false);
                        await branchCatalogReplication.ReplicateLocalMenuToBranchAsync(stoppingToken)
                            .ConfigureAwait(false);
                        _lastPullUtc = now;
                    }

                    delay = hasCatalogPending || hasBillPending
                        ? TimeSpan.FromSeconds(8)
                        : TimeSpan.FromSeconds(20);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogDebug(ex, "Background catalog sync iteration failed.");
            }

            try
            {
                await Task.Delay(delay, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<bool> IsCloudHealthyAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("CloudApi");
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