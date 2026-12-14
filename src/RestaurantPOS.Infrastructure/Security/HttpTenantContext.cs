using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using RestaurantPOS.Application.Abstractions;

namespace RestaurantPOS.Infrastructure.Security;

public sealed class HttpTenantContext(IHttpContextAccessor httpContextAccessor) : ITenantContext
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid? UserId => ParseGuid(User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? User?.FindFirstValue("sub"));

    public Guid? OrganizationId => ParseGuid(User?.FindFirstValue("org_id"));

    public Guid? BranchId => ParseGuid(User?.FindFirstValue("branch_id"));

    public IReadOnlyCollection<string> Permissions =>
        User?.FindAll("permission").Select(claim => claim.Value).ToArray() ?? [];

    public bool HasPermission(string permissionCode) =>
        Permissions.Contains(permissionCode, StringComparer.Ordinal);

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;
}