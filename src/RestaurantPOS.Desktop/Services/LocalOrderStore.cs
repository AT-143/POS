using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public sealed class LocalOrderStore(IDbContextFactory<LocalPosDbContext> dbContextFactory) : ILocalOrderStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task SaveHeldOrderAsync(HeldOrderSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        dbContext.HeldOrders.Add(new HeldOrderRecord
        {
            Id = snapshot.Id,
            Label = snapshot.Label,
            HeldAtUtc = snapshot.HeldAtUtc,
            PayloadJson = JsonSerializer.Serialize(snapshot, JsonOptions),
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<HeldOrderSnapshot>> ListHeldOrdersAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var records = await dbContext.HeldOrders
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return records
            .OrderByDescending(record => record.HeldAtUtc)
            .Select(record => JsonSerializer.Deserialize<HeldOrderSnapshot>(record.PayloadJson, JsonOptions))
            .Where(snapshot => snapshot is not null)
            .Cast<HeldOrderSnapshot>()
            .ToList();
    }

    public async Task<HeldOrderSnapshot?> TakeHeldOrderAsync(Guid heldOrderId, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await dbContext.HeldOrders.FirstOrDefaultAsync(entry => entry.Id == heldOrderId, cancellationToken)
            .ConfigureAwait(false);

        if (record is null)
        {
            return null;
        }

        dbContext.HeldOrders.Remove(record);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JsonSerializer.Deserialize<HeldOrderSnapshot>(record.PayloadJson, JsonOptions);
    }

    public async Task EnqueuePendingAsync(
        string operationType,
        string payloadJson,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        dbContext.PendingTransactions.Add(new PendingTransactionRecord
        {
            Id = Guid.NewGuid(),
            OperationType = operationType,
            PayloadJson = payloadJson,
            IdempotencyKey = idempotencyKey,
            CreatedAtUtc = DateTimeOffset.UtcNow,
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        return await dbContext.PendingTransactions
            .CountAsync(record => record.SyncedAtUtc == null, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<PendingTransactionRecord>> ListUnsyncedPendingAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var pending = await dbContext.PendingTransactions
            .Where(record => record.SyncedAtUtc == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return pending
            .OrderBy(record => record.CreatedAtUtc)
            .ToList();
    }

    public async Task MarkPendingSyncedAsync(Guid pendingId, CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var record = await dbContext.PendingTransactions
            .FirstOrDefaultAsync(entry => entry.Id == pendingId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        record.SyncedAtUtc = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task MarkCatalogPendingSyncedAsync(CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var pending = await dbContext.PendingTransactions
            .Where(record => record.SyncedAtUtc == null && record.OperationType.StartsWith("catalog."))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var now = DateTimeOffset.UtcNow;
        foreach (var record in pending)
        {
            record.SyncedAtUtc = now;
        }

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}