namespace RestaurantPOS.Application.Abstractions;

public interface ITenantContext
{
    Guid? UserId { get; }

    Guid? OrganizationId { get; }

    Guid? BranchId { get; }

    IReadOnlyCollection<string> Permissions { get; }

    bool HasPermission(string permissionCode);
}