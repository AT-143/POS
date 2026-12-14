using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Contracts.Identity;
using RestaurantPOS.Contracts.Tenancy;
using RestaurantPOS.Domain.Entities.Identity;
using RestaurantPOS.Domain.Entities.Tenancy;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services;

public sealed class CloudTenancyService(CloudDbContext dbContext)
{
    public Task<List<Organization>> ListOrganizationsAsync(CancellationToken cancellationToken = default) =>
        dbContext.Organizations.AsNoTracking().OrderBy(entity => entity.Name).ToListAsync(cancellationToken);

    public Task<Organization?> GetOrganizationAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Organizations.AsNoTracking().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<Organization> CreateOrganizationAsync(CreateOrganizationRequest request, CancellationToken cancellationToken = default)
    {
        var organization = new Organization
        {
            Name = request.Name,
            Code = request.Code,
            Gstin = request.Gstin,
            IsActive = true,
        };

        dbContext.Organizations.Add(organization);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return organization;
    }

    public Task<List<Branch>> ListBranchesAsync(Guid organizationId, CancellationToken cancellationToken = default) =>
        dbContext.Branches.AsNoTracking()
            .Where(entity => entity.OrganizationId == organizationId)
            .OrderBy(entity => entity.Name)
            .ToListAsync(cancellationToken);

    public async Task<Branch> CreateBranchAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
    {
        var branch = new Branch
        {
            OrganizationId = request.OrganizationId,
            Name = request.Name,
            Code = request.Code,
            City = request.City,
            IsActive = true,
        };

        dbContext.Branches.Add(branch);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return branch;
    }

    public Task<List<UserAccount>> ListUsersAsync(Guid organizationId, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking()
            .Where(entity => entity.OrganizationId == organizationId)
            .OrderBy(entity => entity.Email)
            .ToListAsync(cancellationToken);

    public async Task<UserAccount> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = new UserAccount
        {
            Id = Guid.NewGuid(),
            OrganizationId = request.OrganizationId,
            BranchId = request.BranchId,
            Email = request.Email,
            DisplayName = request.DisplayName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsActive = true,
        };

        dbContext.Users.Add(user);
        dbContext.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = request.RoleId });
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return user;
    }

    public Task<List<Role>> ListRolesAsync(Guid organizationId, CancellationToken cancellationToken = default) =>
        dbContext.Roles.AsNoTracking()
            .Where(entity => entity.OrganizationId == organizationId)
            .OrderBy(entity => entity.Name)
            .ToListAsync(cancellationToken);
}