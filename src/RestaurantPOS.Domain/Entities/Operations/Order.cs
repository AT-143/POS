using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities.Operations;

public sealed class Order : BranchScopedEntity
{
    public string OrderNumber { get; set; } = string.Empty;

    public OrderType OrderType { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Open;

    public Guid? DiningTableId { get; set; }

    public Guid? TerminalId { get; set; }

    public string? TokenNumber { get; set; }

    public Guid? UserId { get; set; }

    public DiningTable? DiningTable { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];
}