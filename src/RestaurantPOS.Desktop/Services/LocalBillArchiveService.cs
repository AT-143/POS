using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface ILocalBillArchiveService
{
    Task SaveCompletedBillAsync(
        DemoBillSummary bill,
        bool syncedToCloud,
        bool syncedToBranch = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DemoBillSummary>> ListRecentAsync(int take = 100, CancellationToken cancellationToken = default);
}

public sealed class LocalBillArchiveService(IDbContextFactory<LocalPosDbContext> dbFactory) : ILocalBillArchiveService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task SaveCompletedBillAsync(
        DemoBillSummary bill,
        bool syncedToCloud,
        bool syncedToBranch = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var existing = await db.CompletedBills
            .FirstOrDefaultAsync(entry => entry.BillNumber == bill.BillNumber, cancellationToken)
            .ConfigureAwait(false);

        if (existing is not null)
        {
            existing.TokenNumber = bill.TokenNumber;
            existing.PaymentMethod = bill.PaymentMethod;
            existing.GrandTotal = bill.GrandTotal;
            existing.CompletedAtUtc = bill.CompletedAtUtc;
            existing.PreviewWithGst = bill.InvoicePreviewWithGst;
            existing.PreviewWithoutGst = bill.InvoicePreviewWithoutGst;
            existing.ReplayJson = bill.ReplayJson ?? existing.ReplayJson;
            existing.TaxSnapshotJson = bill.TaxSnapshotJson ?? existing.TaxSnapshotJson;
            existing.SyncedToCloud = syncedToCloud || existing.SyncedToCloud;
            existing.SyncedToBranch = syncedToBranch || existing.SyncedToBranch;
        }
        else
        {
            db.CompletedBills.Add(new CompletedBillRecord
            {
                Id = Guid.NewGuid(),
                BillNumber = bill.BillNumber,
                TokenNumber = bill.TokenNumber,
                PaymentMethod = bill.PaymentMethod,
                GrandTotal = bill.GrandTotal,
                CompletedAtUtc = bill.CompletedAtUtc,
                PreviewWithGst = bill.InvoicePreviewWithGst,
                PreviewWithoutGst = bill.InvoicePreviewWithoutGst,
                ReplayJson = bill.ReplayJson,
                TaxSnapshotJson = bill.TaxSnapshotJson,
                SyncedToCloud = syncedToCloud,
                SyncedToBranch = syncedToBranch,
            });
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<DemoBillSummary>> ListRecentAsync(int take = 100, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
            var rows = (await db.CompletedBills
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false))
            .OrderByDescending(record => record.CompletedAtUtc)
            .Take(take)
            .ToList();

            return rows.Select(record => new DemoBillSummary(
                record.BillNumber,
                record.TokenNumber,
                record.PaymentMethod,
                record.GrandTotal,
                record.CompletedAtUtc,
                record.PreviewWithGst,
                record.PreviewWithGst,
                record.PreviewWithoutGst,
                record.ReplayJson,
                record.TaxSnapshotJson)).ToList();
        }
        catch
        {
            return [];
        }
    }
}