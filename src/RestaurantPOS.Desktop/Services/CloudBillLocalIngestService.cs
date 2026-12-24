using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Gst;

namespace RestaurantPOS.Desktop.Services;

/// <summary>When online, copies finalized cloud bills into local SQLite so analytics and session orders stay complete.</summary>
public interface ICloudBillLocalIngestService
{
    Task<int> TryIngestRecentCloudBillsAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudBillLocalIngestService(
    ICloudSessionBootstrap sessionBootstrap,
    ICloudBillingClient cloudBilling,
    ILocalBillArchiveService billArchive) : ICloudBillLocalIngestService
{
    public async Task<int> TryIngestRecentCloudBillsAsync(CancellationToken cancellationToken = default)
    {
        if (!await sessionBootstrap.EnsureSignedInAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var cloudBills = await cloudBilling.ListRecentBillsAsync(500, cancellationToken).ConfigureAwait(false);
        var ingested = 0;

        foreach (var bill in cloudBills)
        {
            cancellationToken.ThrowIfCancellationRequested();

            BillDetailDto? detail = null;
            try
            {
                detail = await cloudBilling.GetBillDetailAsync(bill.BillNumber, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // Keep summary-only row.
            }

            var summary = new DemoBillSummary(
                bill.BillNumber,
                bill.TokenNumber,
                bill.PaymentMethod,
                bill.GrandTotal,
                bill.FinalizedAtUtc ?? DateTimeOffset.UtcNow,
                TaxSnapshotJson: detail?.TaxSnapshotJson);

            await billArchive.SaveCompletedBillAsync(summary, syncedToCloud: true, syncedToBranch: false, cancellationToken)
                .ConfigureAwait(false);
            ingested += 1;
        }

        return ingested;
    }
}