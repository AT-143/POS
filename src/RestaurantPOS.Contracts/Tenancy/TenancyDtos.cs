namespace RestaurantPOS.Contracts.Tenancy;

public sealed record OrganizationDto(Guid Id, string Name, string Code, string? Gstin, bool IsActive);

public sealed record CreateOrganizationRequest(string Name, string Code, string? Gstin);

public sealed record UpdateOrganizationRequest(string Name, string? Gstin, bool IsActive);

public sealed record BranchDto(Guid Id, Guid OrganizationId, string Name, string Code, string? City, bool IsActive);

public sealed record CreateBranchRequest(Guid OrganizationId, string Name, string Code, string? City);

public sealed record UpdateBranchRequest(string Name, string? City, bool IsActive);