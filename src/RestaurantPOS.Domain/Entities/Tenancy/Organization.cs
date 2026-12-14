using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Tenancy;

public sealed class Organization : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string? Gstin { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Branch> Branches { get; set; } = [];
}