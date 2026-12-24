using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public interface ICloudExpenseSyncService
{
    Task<int> PushUnsyncedAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudExpenseSyncService(
    ILocalExpenseStore store,
    ICloudExpenseClient cloudExpense,
    ICloudSessionBootstrap sessionBootstrap,
    IOptions<DesktopOptions> options,
    ILogger<CloudExpenseSyncService> logger) : ICloudExpenseSyncService
{
    public async Task<int> PushUnsyncedAsync(CancellationToken cancellationToken = default)
    {
        if (!options.Value.UseCloudMenuAndBills)
        {
            return 0;
        }

        if (!await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var pending = await store.ListUnsyncedToCloudAsync(50, cancellationToken).ConfigureAwait(false);
        var pushed = 0;
        foreach (var record in pending)
        {
            if (await cloudExpense.PushAsync(record, cancellationToken).ConfigureAwait(false))
            {
                await store.MarkSyncedToCloudAsync(record.Id, cancellationToken).ConfigureAwait(false);
                pushed += 1;
            }
        }

        if (pushed > 0)
        {
            logger.LogInformation("Pushed {Count} expense(s) to Neon/cloud.", pushed);
        }

        return pushed;
    }
}