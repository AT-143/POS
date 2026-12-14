using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Sync;

public sealed class SyncInboxMessage : BranchScopedEntity
{
    public string MessageId { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset ReceivedAtUtc { get; set; }

    public DateTimeOffset? ProcessedAtUtc { get; set; }
}