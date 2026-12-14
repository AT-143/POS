namespace RestaurantPOS.Contracts.Identity;

public sealed record UserDto(
    Guid Id,
    Guid OrganizationId,
    Guid? BranchId,
    string Email,
    string DisplayName,
    bool IsActive);

public sealed record CreateUserRequest(
    Guid OrganizationId,
    Guid? BranchId,
    string Email,
    string DisplayName,
    string Password,
    Guid RoleId);

public sealed record UpdateUserRequest(string DisplayName, bool IsActive, Guid? BranchId);