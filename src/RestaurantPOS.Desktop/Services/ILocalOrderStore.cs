using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Services;

public sealed class HeldOrderSnapshot
{
    public Guid Id { get; init; }

    public string Label { get; init; } = string.Empty;

    public DateTimeOffset HeldAtUtc { get; init; }

    public PosOrderType OrderType { get; init; }

    public string BillNumber { get; init; } = string.Empty;

    public string TokenNumber { get; init; } = string.Empty;

    public IReadOnlyList<CartLineItem> Lines { get; init; } = [];

    public string? CustomerName { get; init; }

    public string? CustomerPhone { get; init; }

    public decimal DiscountAmount { get; init; }

    public bool IsGstEnabled { get; init; } = true;
}

public interface ILocalOrderStore
{
    Task SaveHeldOrderAsync(HeldOrderSnapshot snapshot, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HeldOrderSnapshot>> ListHeldOrdersAsync(CancellationToken cancellationToken = default);

    Task<HeldOrderSnapshot?> TakeHeldOrderAsync(Guid heldOrderId, CancellationToken cancellationToken = default);

    Task EnqueuePendingAsync(string operationType, string payloadJson, string idempotencyKey, CancellationToken cancellationToken = default);

    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PendingTransactionRecord>> ListUnsyncedPendingAsync(CancellationToken cancellationToken = default);

    Task MarkPendingSyncedAsync(Guid pendingId, CancellationToken cancellationToken = default);

    Task MarkCatalogPendingSyncedAsync(CancellationToken cancellationToken = default);
}