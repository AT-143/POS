using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Identity;
using RestaurantPOS.Contracts.Tenancy;
using RestaurantPOS.Infrastructure.Services;

namespace RestaurantPOS.CloudApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/organizations")]
public sealed class OrganizationsController(CloudTenancyService tenancyService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.OrganizationsRead)]
    public async Task<ActionResult<IEnumerable<OrganizationDto>>> List(CancellationToken cancellationToken)
    {
        var organizations = await tenancyService.ListOrganizationsAsync(cancellationToken).ConfigureAwait(false);
        return Ok(organizations.Select(entity => new OrganizationDto(entity.Id, entity.Name, entity.Code, entity.Gstin, entity.IsActive)));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.OrganizationsRead)]
    public async Task<ActionResult<OrganizationDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var organization = await tenancyService.GetOrganizationAsync(id, cancellationToken).ConfigureAwait(false);
        return organization is null
            ? NotFound()
            : Ok(new OrganizationDto(organization.Id, organization.Name, organization.Code, organization.Gstin, organization.IsActive));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.OrganizationsWrite)]
    public async Task<ActionResult<OrganizationDto>> Create(
        [FromBody] CreateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var organization = await tenancyService.CreateOrganizationAsync(request, cancellationToken).ConfigureAwait(false);
        return CreatedAtAction(
            nameof(Get),
            new { id = organization.Id },
            new OrganizationDto(organization.Id, organization.Name, organization.Code, organization.Gstin, organization.IsActive));
    }
}

[ApiController]
[Authorize]
[Route("api/v1/branches")]
public sealed class BranchesController(CloudTenancyService tenancyService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.BranchesRead)]
    public async Task<ActionResult<IEnumerable<BranchDto>>> List(
        [FromQuery] Guid organizationId,
        CancellationToken cancellationToken)
    {
        var branches = await tenancyService.ListBranchesAsync(organizationId, cancellationToken).ConfigureAwait(false);
        return Ok(branches.Select(entity => new BranchDto(entity.Id, entity.OrganizationId, entity.Name, entity.Code, entity.City, entity.IsActive)));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.BranchesWrite)]
    public async Task<ActionResult<BranchDto>> Create(
        [FromBody] CreateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var branch = await tenancyService.CreateBranchAsync(request, cancellationToken).ConfigureAwait(false);
        return Ok(new BranchDto(branch.Id, branch.OrganizationId, branch.Name, branch.Code, branch.City, branch.IsActive));
    }
}

[ApiController]
[Authorize]
[Route("api/v1/users")]
public sealed class UsersController(CloudTenancyService tenancyService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.UsersRead)]
    public async Task<ActionResult<IEnumerable<UserDto>>> List(
        [FromQuery] Guid organizationId,
        CancellationToken cancellationToken)
    {
        var users = await tenancyService.ListUsersAsync(organizationId, cancellationToken).ConfigureAwait(false);
        return Ok(users.Select(entity => new UserDto(entity.Id, entity.OrganizationId, entity.BranchId, entity.Email, entity.DisplayName, entity.IsActive)));
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.UsersWrite)]
    public async Task<ActionResult<UserDto>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await tenancyService.CreateUserAsync(request, cancellationToken).ConfigureAwait(false);
        return Ok(new UserDto(user.Id, user.OrganizationId, user.BranchId, user.Email, user.DisplayName, user.IsActive));
    }
}

[ApiController]
[Authorize]
[Route("api/v1/roles")]
public sealed class RolesController(CloudTenancyService tenancyService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionPolicies.UsersRead)]
    public async Task<ActionResult<IEnumerable<object>>> List(
        [FromQuery] Guid organizationId,
        CancellationToken cancellationToken)
    {
        var roles = await tenancyService.ListRolesAsync(organizationId, cancellationToken).ConfigureAwait(false);
        return Ok(roles.Select(entity => new { entity.Id, entity.Name, entity.Description }));
    }
}