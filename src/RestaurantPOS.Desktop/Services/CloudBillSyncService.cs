using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface ICloudBillSyncService
{
    Task<int> DrainPendingBillsAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudBillSyncService(
    ICloudBillingClient cloudBilling,
    ILocalOrderStore localOrderStore,
    ICloudSessionBootstrap sessionBootstrap,
    IOptions<DesktopOptions> options,
    ILogger<CloudBillSyncService> logger) : ICloudBillSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<int> DrainPendingBillsAsync(CancellationToken cancellationToken = default)
    {
        if (!options.Value.UseCloudMenuAndBills
            || !await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var pending = await localOrderStore.ListUnsyncedPendingAsync(cancellationToken).ConfigureAwait(false);
        var synced = 0;

        foreach (var record in pending.Where(item => item.OperationType == "bill.finalize"))
        {
            if (await TryPushBillAsync(record, cancellationToken).ConfigureAwait(false))
            {
                await localOrderStore.MarkPendingSyncedAsync(record.Id, cancellationToken).ConfigureAwait(false);
                synced += 1;
            }
        }

        if (synced > 0)
        {
            logger.LogInformation("Pushed {Count} bill(s) to Neon/cloud.", synced);
        }

        return synced;
    }

    private async Task<bool> TryPushBillAsync(PendingTransactionRecord record, CancellationToken cancellationToken)
    {
        PendingBillPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<PendingBillPayload>(record.PayloadJson, JsonOptions);
        }
        catch
        {
            return false;
        }

        if (payload is null || payload.Lines.Count == 0)
        {
            return false;
        }

        var request = new FinalizeBillRequest(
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

        try
        {
            return await cloudBilling.FinalizeAsync(request, cancellationToken).ConfigureAwait(false) is not null;
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "bill.finalize push failed for {BillNumber}.", payload.BillNumber);
            return false;
        }
    }
}