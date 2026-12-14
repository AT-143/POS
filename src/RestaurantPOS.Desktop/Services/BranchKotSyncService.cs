using System.Text.Json;
using Microsoft.Extensions.Logging;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchKotSyncService
{
    Task<int> DrainPendingKotsAsync(CancellationToken cancellationToken = default);
}

public sealed class BranchKotSyncService(
    IBranchKitchenClient branchKitchen,
    ILocalOrderStore localOrderStore,
    ICloudSessionBootstrap sessionBootstrap,
    ILogger<BranchKotSyncService> logger) : IBranchKotSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<int> DrainPendingKotsAsync(CancellationToken cancellationToken = default)
    {
        if (!await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var pending = await localOrderStore.ListUnsyncedPendingAsync(cancellationToken).ConfigureAwait(false);
        var synced = 0;

        foreach (var record in pending.Where(item => item.OperationType == "kot.send"))
        {
            if (await TryPushKotAsync(record, cancellationToken).ConfigureAwait(false))
            {
                await localOrderStore.MarkPendingSyncedAsync(record.Id, cancellationToken).ConfigureAwait(false);
                synced += 1;
            }
        }

        if (synced > 0)
        {
            logger.LogInformation("Pushed {Count} KOT(s) to branch API.", synced);
        }

        return synced;
    }

    private async Task<bool> TryPushKotAsync(PendingTransactionRecord record, CancellationToken cancellationToken)
    {
        HeldOrderSnapshot? snapshot;
        try
        {
            snapshot = JsonSerializer.Deserialize<HeldOrderSnapshot>(record.PayloadJson, JsonOptions);
        }
        catch
        {
            return false;
        }

        if (snapshot is null || snapshot.Lines.Count == 0)
        {
            return false;
        }

        var request = new KotSendRequest(
            record.IdempotencyKey,
            snapshot.BillNumber,
            snapshot.TokenNumber,
            snapshot.OrderType.ToString(),
            snapshot.Lines.Select(line => new KotSendLineDto(
                line.ProductId,
                line.CategoryId,
                line.ProductName,
                line.Quantity,
                line.Notes)).ToList());

        try
        {
            return await branchKitchen.SendKotAsync(request, cancellationToken).ConfigureAwait(false) is not null;
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "kot.send push failed for {BillNumber}.", snapshot.BillNumber);
            return false;
        }
    }
}