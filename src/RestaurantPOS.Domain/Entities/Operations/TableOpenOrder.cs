using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Operations;

/// <summary>Open dine-in cart for a numbered table (counter + waiter apps).</summary>
public sealed class TableOpenOrder : BranchScopedEntity
{
    public int TableNumber { get; set; }

    public string PayloadJson { get; set; } = "{}";

    public DateTimeOffset UpdatedAtUtc { get; set; }
}