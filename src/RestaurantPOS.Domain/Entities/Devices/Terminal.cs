using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Devices;

public sealed class Terminal : BranchScopedEntity
{
    public Guid? DeviceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string TerminalNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Device? Device { get; set; }
}