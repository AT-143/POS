using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Identity;

public sealed class Role : TenantEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];

    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}