using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

/// <summary>On startup, establishes Cloud API session for Neon menu/bill sync without using the Settings login UI.</summary>
public sealed class DemoSignInHostedService(
    ICloudSessionBootstrap sessionBootstrap,
    DemoActivityStore demoActivity,
    ICloudBillingClient cloudBilling,
    ICloudCatalogSyncService catalogSync,
    ILocalBillArchiveService billArchive,
    ICloudBillSyncService billSync,
    IOptions<DesktopOptions> options,
    ILogger<DemoSignInHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var desktop = options.Value;
        if (!desktop.UseCloudMenuAndBills || desktop.UseSampleCatalog)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            if (await sessionBootstrap.EnsureSignedInAsync(stoppingToken).ConfigureAwait(false))
            {
                try
                {
                    await catalogSync.DrainPendingAsync(stoppingToken).ConfigureAwait(false);
                    await catalogSync.ReconcileLocalToCloudAsync(drainPendingFirst: false, stoppingToken)
                        .ConfigureAwait(false);
                    await billSync.DrainPendingBillsAsync(stoppingToken).ConfigureAwait(false);
                    await demoActivity.MergeFromCloudAndLocalAsync(cloudBilling, billArchive, stoppingToken)
                        .ConfigureAwait(false);
                    logger.LogInformation("Initial Neon sync finished without using Settings login.");
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning(ex, "Post cloud sign-in sync failed; background sync will retry.");
                }

                return;
            }

            logger.LogDebug("Waiting to auto sign-in for Neon sync (.env.local credentials)...");
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}