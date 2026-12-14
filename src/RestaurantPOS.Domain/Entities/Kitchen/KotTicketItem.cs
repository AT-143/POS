using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Kitchen;

public sealed class KotTicketItem : BranchScopedEntity
{
    public Guid KotTicketId { get; set; }

    public Guid OrderItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public string? Notes { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? CategoryId { get; set; }

    public bool IsCancelled { get; set; }

    public bool IsIncremental { get; set; }

    public KotTicket KotTicket { get; set; } = null!;
}