using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Devices;

public sealed class Device : BranchScopedEntity
{
    public string Name { get; set; } = string.Empty;

    public string DeviceKey { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public bool IsRegistered { get; set; }

    public DateTimeOffset? RegisteredAtUtc { get; set; }

    public ICollection<Terminal> Terminals { get; set; } = [];
}