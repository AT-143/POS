using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Gst;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public interface IBranchBillArchiveSyncService
{
    Task<int> PushUnsyncedBillsAsync(CancellationToken cancellationToken = default);
}

/// <summary>Pushes completed bills from local SQLite into the branch API so analytics stay accurate.</summary>
public sealed class BranchBillArchiveSyncService(
    IDbContextFactory<LocalPosDbContext> dbFactory,
    IBranchBillingClient branchBilling,
    IApiSession session,
    IOptions<DesktopOptions> options,
    ILogger<BranchBillArchiveSyncService> logger) : IBranchBillArchiveSyncService
{
    private const int MaxBillsPerRun = 5;
    private const int MaxAttemptsBeforeSkip = 2;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<int> PushUnsyncedBillsAsync(CancellationToken cancellationToken = default)
    {
        if (!session.IsAuthenticated)
        {
            return 0;
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var pending = await db.CompletedBills
            .Where(bill => !bill.SyncedToBranch && bill.ReplayJson != null && bill.BranchSyncAttempts < MaxAttemptsBeforeSkip)
            .OrderBy(bill => bill.CompletedAtUtc)
            .Take(MaxBillsPerRun)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var pushed = 0;
        foreach (var record in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await TryPushAsync(record, cancellationToken).ConfigureAwait(false))
            {
                record.SyncedToBranch = true;
                pushed += 1;
            }
            else
            {
                record.BranchSyncAttempts += 1;
                if (record.BranchSyncAttempts >= MaxAttemptsBeforeSkip)
                {
                    logger.LogDebug(
                        "Skipping further branch sync for bill {BillNumber} after {Attempts} failed attempt(s).",
                        record.BillNumber,
                        record.BranchSyncAttempts);
                }
            }
        }

        if (pending.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        if (pushed > 0)
        {
            logger.LogInformation("Synced {Count} completed bill(s) to branch for analytics.", pushed);
        }

        return pushed;
    }

    private async Task<bool> TryPushAsync(CompletedBillRecord record, CancellationToken cancellationToken)
    {
        DemoBillReplayData? replay;
        try
        {
            replay = JsonSerializer.Deserialize<DemoBillReplayData>(record.ReplayJson!, JsonOptions);
        }
        catch
        {
            return false;
        }

        if (replay is null || replay.Lines.Count == 0)
        {
            return false;
        }

        var request = new FinalizeBillRequest(
            replay.BillNumber,
            replay.TokenNumber,
            replay.CustomerName,
            null,
            replay.DiscountAmount,
            options.Value.PlaceOfSupplyStateCode,
            record.PaymentMethod,
            null,
            replay.Lines.Select(line => new GstBillLineRequestDto(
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
            return await branchBilling.FinalizeAsync(request, cancellationToken).ConfigureAwait(false) is not null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogDebug(ex, "Branch finalize failed for archived bill {BillNumber}.", record.BillNumber);
            return false;
        }
    }
}