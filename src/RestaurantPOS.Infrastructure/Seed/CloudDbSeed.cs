using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Domain.Constants;
using RestaurantPOS.Domain.Entities.Identity;
using RestaurantPOS.Domain.Entities.Tenancy;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Seed;

public static class CloudDbSeed
{
    public static async Task SeedAsync(
        CloudDbContext dbContext,
        ILogger logger,
        CloudSeedOptions seedOptions,
        CancellationToken cancellationToken = default)
    {
        var isSqlite = IsSqlite(dbContext);
        if (isSqlite)
        {
            await dbContext.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }

        if (await dbContext.Organizations.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var options = ResolveSeedOptions(seedOptions, isSqlite, logger);
        if (options is null)
        {
            return;
        }

        logger.LogInformation(
            "Seeding Neon/cloud identity: organization {OrgCode}, admin {AdminEmail}.",
            options.OrganizationCode,
            options.AdminEmail);

        var organization = new Organization
        {
            Id = SeedIds.OrganizationId,
            Name = options.OrganizationName,
            Code = options.OrganizationCode,
            Gstin = options.OrganizationGstin,
            IsActive = true,
        };

        var branch = new Branch
        {
            Id = SeedIds.BranchId,
            OrganizationId = organization.Id,
            Name = options.BranchName,
            Code = options.BranchCode,
            City = options.BranchCity,
            IsActive = true,
        };

        var permissions = new[]
        {
            PermissionCodes.OrganizationsRead,
            PermissionCodes.OrganizationsWrite,
            PermissionCodes.BranchesRead,
            PermissionCodes.BranchesWrite,
            PermissionCodes.UsersRead,
            PermissionCodes.UsersWrite,
            PermissionCodes.DevicesRegister,
            PermissionCodes.CatalogWrite,
            PermissionCodes.OrdersWrite,
            PermissionCodes.BillsWrite,
            PermissionCodes.ReportsRead,
            PermissionCodes.PrintersWrite,
            PermissionCodes.KitchenRead,
        }.Select(code => new Permission
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = code.Replace('.', ' '),
        }).ToList();

        var adminRole = new Role
        {
            Id = SeedIds.AdminRoleId,
            OrganizationId = organization.Id,
            Name = "Administrator",
            Description = "Full access",
        };

        var adminUser = new UserAccount
        {
            Id = SeedIds.AdminUserId,
            OrganizationId = organization.Id,
            BranchId = branch.Id,
            Email = options.AdminEmail.Trim().ToLowerInvariant(),
            DisplayName = options.AdminDisplayName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(options.AdminPassword),
            IsActive = true,
        };

        dbContext.Organizations.Add(organization);
        dbContext.Branches.Add(branch);
        dbContext.Permissions.AddRange(permissions);
        dbContext.Roles.Add(adminRole);
        dbContext.Users.Add(adminUser);

        dbContext.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
        dbContext.RolePermissions.AddRange(permissions.Select(permission => new RolePermission
        {
            RoleId = adminRole.Id,
            PermissionId = permission.Id,
        }));

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        logger.LogInformation(
            "Neon seed complete. Sign in with {AdminEmail} (password from RestaurantPOS:CloudSeed:AdminPassword / .env.local).",
            options.AdminEmail);
    }

    private static CloudSeedOptions? ResolveSeedOptions(CloudSeedOptions configured, bool isSqlite, ILogger logger)
    {
        if (!string.IsNullOrWhiteSpace(configured.AdminPassword))
        {
            return configured;
        }

        if (isSqlite)
        {
            return CloudSeedOptions.IntegrationTestDefaults;
        }

        logger.LogError(
            "Neon has no organization yet but {Section} AdminPassword is empty. " +
            "Set RESTAURANTPOS_SEED_ADMIN_PASSWORD in .env.local (or RestaurantPOS__CloudSeed__AdminPassword) and restart Cloud API.",
            CloudSeedOptions.SectionName);
        return null;
    }

    private static bool IsSqlite(DbContext dbContext) =>
        dbContext.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;
}