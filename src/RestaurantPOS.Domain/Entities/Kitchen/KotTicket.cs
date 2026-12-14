using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Kitchen;

public sealed class KotTicket : BranchScopedEntity
{
    public Guid OrderId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public KotTicketStatus Status { get; set; } = KotTicketStatus.Pending;

    public bool IsPrinted { get; set; }

    public Guid? PrinterId { get; set; }

    public Guid? KitchenStationId { get; set; }

    public bool IsIncremental { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    public DateTimeOffset? PrintedAtUtc { get; set; }

    public ICollection<KotTicketItem> Items { get; set; } = [];
}