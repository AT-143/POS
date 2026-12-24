using Microsoft.Extensions.Logging;
using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

/// <summary>Local table cache with Branch API as shared source for waiter apps.</summary>
public sealed class BranchSyncedTableOrderStore(
    TableOrderStore local,
    IBranchTableOrderClient branch,
    ILogger<BranchSyncedTableOrderStore> logger) : ITableOrderStore
{
    public async Task<TableOrderState?> GetAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        var remote = await branch.GetAsync(tableNumber, cancellationToken).ConfigureAwait(false);
        if (remote is not null)
        {
            await local.SaveAsync(remote, cancellationToken).ConfigureAwait(false);
            return remote;
        }

        return await local.GetAsync(tableNumber, cancellationToken).ConfigureAwait(false);
    }

    public async Task SaveAsync(TableOrderState state, CancellationToken cancellationToken = default)
    {
        await local.SaveAsync(state, cancellationToken).ConfigureAwait(false);
        if (!await branch.UpsertAsync(state, merge: false, cancellationToken).ConfigureAwait(false))
        {
            logger.LogDebug("Branch table order sync skipped (offline or unsigned) for table {Table}.", state.TableNumber);
        }
    }

    public async Task ClearAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        await local.ClearAsync(tableNumber, cancellationToken).ConfigureAwait(false);
        if (!await branch.ClearAsync(tableNumber, cancellationToken).ConfigureAwait(false))
        {
            logger.LogDebug("Branch table clear skipped (offline or unsigned) for table {Table}.", tableNumber);
        }
    }

    public async Task<IReadOnlyList<TableOrderSummary>> ListSummariesAsync(CancellationToken cancellationToken = default)
    {
        var remote = await branch.ListSummariesAsync(cancellationToken).ConfigureAwait(false);
        if (remote is not null)
        {
            foreach (var summary in remote.Where(summary => summary.IsOccupied))
            {
                var order = await branch.GetAsync(summary.TableNumber, cancellationToken).ConfigureAwait(false);
                if (order is not null)
                {
                    await local.SaveAsync(order, cancellationToken).ConfigureAwait(false);
                }
            }

            return remote;
        }

        return await local.ListSummariesAsync(cancellationToken).ConfigureAwait(false);
    }
}