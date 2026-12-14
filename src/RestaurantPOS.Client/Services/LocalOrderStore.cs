using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Client.Models;
using RestaurantPOS.Client.Persistence;

namespace RestaurantPOS.Client.Services;

public interface ILocalOrderStore
{
    Task SaveHeldOrderAsync(HeldOrderSnapshot snapshot, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HeldOrderSnapshot>> ListHeldOrdersAsync(CancellationToken cancellationToken = default);

    Task<HeldOrderSnapshot?> TakeHeldOrderAsync(Guid heldOrderId, CancellationToken cancellationToken = default);

    Task EnqueuePendingAsync(string operationType, string payloadJson, string idempotencyKey, CancellationToken cancellationToken = default);

    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PendingTransactionRecord>> ListUnsyncedPendingAsync(CancellationToken cancellationToken = default);

    Task MarkPendingSyncedAsync(Guid pendingId, CancellationToken cancellationToken = default);

    Task AddOrderHistoryAsync(OrderHistoryEntry entry, string payloadJson, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderHistoryEntry>> ListOrderHistoryAsync(int take = 50, CancellationToken cancellationToken = default);
}

public sealed class LocalOrderStore(MobilePosDbContext dbContext) : ILocalOrderStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task SaveHeldOrderAsync(HeldOrderSnapshot snapshot, CancellationToken cancellationToken = default)
    {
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
        var records = await dbContext.HeldOrders.ToListAsync(cancellationToken).ConfigureAwait(false);
        return records
            .OrderByDescending(record => record.HeldAtUtc)
            .Select(record => JsonSerializer.Deserialize<HeldOrderSnapshot>(record.PayloadJson, JsonOptions))
            .Where(snapshot => snapshot is not null)
            .Cast<HeldOrderSnapshot>()
            .ToList();
    }

    public async Task<HeldOrderSnapshot?> TakeHeldOrderAsync(Guid heldOrderId, CancellationToken cancellationToken = default)
    {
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

    public Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default) =>
        dbContext.PendingTransactions.CountAsync(record => record.SyncedAtUtc == null, cancellationToken);

    public async Task<IReadOnlyList<PendingTransactionRecord>> ListUnsyncedPendingAsync(CancellationToken cancellationToken = default) =>
        await dbContext.PendingTransactions
            .Where(record => record.SyncedAtUtc == null)
            .OrderBy(record => record.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task MarkPendingSyncedAsync(Guid pendingId, CancellationToken cancellationToken = default)
    {
        var record = await dbContext.PendingTransactions.FirstOrDefaultAsync(entry => entry.Id == pendingId, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        record.SyncedAtUtc = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AddOrderHistoryAsync(OrderHistoryEntry entry, string payloadJson, CancellationToken cancellationToken = default)
    {
        dbContext.OrderHistory.Add(new OrderHistoryRecord
        {
            Id = entry.Id,
            BillNumber = entry.BillNumber,
            TokenNumber = entry.TokenNumber,
            GrandTotal = entry.GrandTotal,
            PaymentMethod = entry.PaymentMethod,
            PayloadJson = payloadJson,
            CompletedAtUtc = entry.CompletedAtUtc,
            SyncedToBranch = entry.SyncedToBranch,
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<OrderHistoryEntry>> ListOrderHistoryAsync(int take = 50, CancellationToken cancellationToken = default)
    {
        var records = await dbContext.OrderHistory
            .AsNoTracking()
            .OrderByDescending(record => record.CompletedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return records.Select(record => new OrderHistoryEntry
        {
            Id = record.Id,
            BillNumber = record.BillNumber,
            TokenNumber = record.TokenNumber,
            GrandTotal = record.GrandTotal,
            PaymentMethod = record.PaymentMethod,
            CompletedAtUtc = record.CompletedAtUtc,
            SyncedToBranch = record.SyncedToBranch,
        }).ToList();
    }
}