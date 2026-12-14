using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Entities.Printing;

namespace RestaurantPOS.Domain.Entities.Kitchen;

public sealed class KitchenStation : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public Guid? DefaultPrinterId { get; set; }

    public bool IsActive { get; set; } = true;

    public Printer? DefaultPrinter { get; set; }
}