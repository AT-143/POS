using Microsoft.AspNetCore.Authorization;
using RestaurantPOS.Domain.Constants;

namespace RestaurantPOS.Application.Authorization;

public sealed class PermissionRequirement(string permissionCode) : IAuthorizationRequirement
{
    public string PermissionCode { get; } = permissionCode;
}

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.Claims.Any(claim =>
                claim.Type == "permission"
                && string.Equals(claim.Value, requirement.PermissionCode, StringComparison.Ordinal)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public static class PermissionPolicies
{
    public const string OrganizationsRead = "perm:organizations.read";
    public const string OrganizationsWrite = "perm:organizations.write";
    public const string BranchesRead = "perm:branches.read";
    public const string BranchesWrite = "perm:branches.write";
    public const string UsersRead = "perm:users.read";
    public const string UsersWrite = "perm:users.write";
    public const string DevicesRegister = "perm:devices.register";
    public const string CatalogWrite = "perm:catalog.write";
    public const string OrdersWrite = "perm:orders.write";
    public const string BillsWrite = "perm:bills.write";
    public const string ReportsRead = "perm:reports.read";
    public const string PrintersWrite = "perm:printers.write";
    public const string KitchenRead = "perm:kitchen.read";

    public static string Name(string permissionCode) => $"perm:{permissionCode}";

    public static void Register(AuthorizationOptions options)
    {
        foreach (var permission in PermissionCodes.All)
        {
            options.AddPolicy(Name(permission), policy =>
                policy.Requirements.Add(new PermissionRequirement(permission)));
        }
    }
}