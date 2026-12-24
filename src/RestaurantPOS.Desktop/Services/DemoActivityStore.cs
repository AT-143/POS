using System.Collections.ObjectModel;
using System.Windows;

namespace RestaurantPOS.Desktop.Services;

public sealed record DemoBillSummary(
    string BillNumber,
    string? TokenNumber,
    string PaymentMethod,
    decimal GrandTotal,
    DateTimeOffset CompletedAtUtc,
    string? InvoicePreviewText = null,
    string? InvoicePreviewWithGst = null,
    string? InvoicePreviewWithoutGst = null,
    string? ReplayJson = null,
    string? TaxSnapshotJson = null);

public sealed class DemoActivityStore
{
    private const int MaxItems = 25;

    public ObservableCollection<DemoBillSummary> RecentBills { get; } = [];

    public void ReplaceSessionBills(IEnumerable<DemoBillSummary> bills)
    {
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            RecentBills.Clear();
            foreach (var bill in bills)
            {
                RecentBills.Add(bill);
            }
        });
    }

    public async Task ReloadFromCloudAsync(ICloudBillingClient billing, CancellationToken cancellationToken = default)
    {
        var cloudBills = await billing.ListRecentBillsAsync(100, cancellationToken).ConfigureAwait(false);
        ReplaceSessionBills(cloudBills.Select(bill => new DemoBillSummary(
            bill.BillNumber,
            bill.TokenNumber,
            bill.PaymentMethod,
            bill.GrandTotal,
            bill.FinalizedAtUtc ?? DateTimeOffset.UtcNow)));
    }

    public async Task MergeFromCloudAndLocalAsync(
        ICloudBillingClient billing,
        ILocalBillArchiveService archive,
        CancellationToken cancellationToken = default)
    {
        var local = await archive.ListRecentAsync(100, cancellationToken).ConfigureAwait(false);
        var cloud = await billing.ListRecentBillsAsync(100, cancellationToken).ConfigureAwait(false);

        var merged = new Dictionary<string, DemoBillSummary>(StringComparer.OrdinalIgnoreCase);
        foreach (var bill in local)
        {
            merged[bill.BillNumber] = bill;
        }

        foreach (var bill in cloud)
        {
            if (merged.TryGetValue(bill.BillNumber, out var existing))
            {
                merged[bill.BillNumber] = existing with
                {
                    TokenNumber = bill.TokenNumber ?? existing.TokenNumber,
                    PaymentMethod = bill.PaymentMethod,
                    GrandTotal = bill.GrandTotal,
                    CompletedAtUtc = bill.FinalizedAtUtc ?? existing.CompletedAtUtc,
                };
            }
            else
            {
                merged[bill.BillNumber] = new DemoBillSummary(
                    bill.BillNumber,
                    bill.TokenNumber,
                    bill.PaymentMethod,
                    bill.GrandTotal,
                    bill.FinalizedAtUtc ?? DateTimeOffset.UtcNow);
            }
        }

        ReplaceSessionBills(merged.Values.OrderByDescending(item => item.CompletedAtUtc));
    }

    public async Task HydrateFromLocalArchiveAsync(
        ILocalBillArchiveService archive,
        CancellationToken cancellationToken = default)
    {
        var local = await archive.ListRecentAsync(100, cancellationToken).ConfigureAwait(false);
        if (local.Count > 0)
        {
            ReplaceSessionBills(local);
        }
    }

    public void RecordBill(
        string billNumber,
        string? tokenNumber,
        string paymentMethod,
        decimal grandTotal,
        string? invoicePreviewWithGst = null,
        string? invoicePreviewWithoutGst = null,
        string? replayJson = null)
    {
        System.Windows.Application.Current?.Dispatcher.Invoke(() =>
        {
            RecentBills.Insert(0, new DemoBillSummary(
                billNumber,
                tokenNumber,
                paymentMethod,
                grandTotal,
                DateTimeOffset.Now,
                invoicePreviewWithGst,
                invoicePreviewWithGst,
                invoicePreviewWithoutGst,
                replayJson));
            while (RecentBills.Count > MaxItems)
            {
                RecentBills.RemoveAt(RecentBills.Count - 1);
            }
        });
    }
}