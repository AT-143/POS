using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Identity;

public sealed class Permission : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}