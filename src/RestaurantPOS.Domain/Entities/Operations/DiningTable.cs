using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Operations;

public sealed class DiningTable : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;
}