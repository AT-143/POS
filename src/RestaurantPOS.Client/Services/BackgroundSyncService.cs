using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Contracts.Printing;

namespace RestaurantPOS.Client.Services;

/// <summary>Drains SQLite recovery queue to the branch API when reachable.</summary>
public sealed class BackgroundSyncService(
    ILocalOrderStore localOrderStore,
    IBranchPosApiClient branchApi,
    IApiSession session,
    IOptions<MobileClientOptions> options,
    ILogger<BackgroundSyncService> logger) : IMobileBackgroundWorker
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task StartAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (session.IsAuthenticated && await branchApi.PingHealthAsync(stoppingToken).ConfigureAwait(false))
            {
                await DrainPendingAsync(stoppingToken).ConfigureAwait(false);
            }

            await Task.Delay(TimeSpan.FromSeconds(options.Value.ConnectivityPollIntervalSeconds), stoppingToken).ConfigureAwait(false);
        }
    }

    internal async Task<int> DrainPendingAsync(CancellationToken cancellationToken)
    {
        var pending = await localOrderStore.ListUnsyncedPendingAsync(cancellationToken).ConfigureAwait(false);
        var synced = 0;

        foreach (var record in pending)
        {
            var ok = record.OperationType switch
            {
                "kot.send" => await TrySyncKotAsync(record, cancellationToken).ConfigureAwait(false),
                "bill.finalize" => await TrySyncBillAsync(record, cancellationToken).ConfigureAwait(false),
                _ => false,
            };

            if (ok)
            {
                await localOrderStore.MarkPendingSyncedAsync(record.Id, cancellationToken).ConfigureAwait(false);
                synced += 1;
            }
        }

        if (synced > 0)
        {
            logger.LogInformation("Synced {Count} pending branch operation(s).", synced);
        }

        return synced;
    }

    private async Task<bool> TrySyncKotAsync(Persistence.PendingTransactionRecord record, CancellationToken cancellationToken)
    {
        var snapshot = JsonSerializer.Deserialize<HeldOrderSnapshot>(record.PayloadJson, JsonOptions);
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

        return await branchApi.SendKotAsync(request, cancellationToken).ConfigureAwait(false) is not null;
    }

    private async Task<bool> TrySyncBillAsync(Persistence.PendingTransactionRecord record, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Deserialize<PendingBillPayload>(record.PayloadJson, JsonOptions);
        if (payload is null || payload.Lines.Count == 0)
        {
            return false;
        }

        var finalize = new FinalizeBillRequest(
            payload.BillNumber,
            payload.TokenNumber,
            payload.CustomerName,
            payload.CustomerPhone,
            payload.DiscountAmount,
            options.Value.PlaceOfSupplyStateCode,
            payload.PaymentMethod,
            null,
            payload.Lines.Select(line => new GstBillLineRequestDto(
                line.Id,
                line.ProductId,
                line.ProductName,
                line.Quantity,
                line.UnitPrice,
                line.TaxProfile.ClassificationId,
                line.TaxProfile.ClassificationCode,
                line.TaxProfile.SupplyCategory.ToString(),
                line.TaxProfile.HsnSac,
                line.TaxProfile.CgstRate,
                line.TaxProfile.SgstRate,
                line.TaxProfile.IgstRate,
                line.TaxProfile.CessRate,
                line.TaxProfile.IsInclusive)).ToList());

        return await branchApi.FinalizeBillAsync(finalize, cancellationToken).ConfigureAwait(false) is not null;
    }
}