using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Sync;

public sealed class SyncOutboxMessage : BranchScopedEntity
{
    public string AggregateType { get; set; } = string.Empty;

    public Guid AggregateId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";

    public string IdempotencyKey { get; set; } = string.Empty;

    public DateTimeOffset? ProcessedAtUtc { get; set; }

    public int AttemptCount { get; set; }
}