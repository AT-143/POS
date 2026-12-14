using RestaurantPOS.Domain.Common;
using RestaurantPOS.Domain.Entities.Tenancy;

namespace RestaurantPOS.Domain.Entities.Identity;

public sealed class UserAccount : TenantEntity
{
    public Guid? BranchId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Branch? Branch { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}