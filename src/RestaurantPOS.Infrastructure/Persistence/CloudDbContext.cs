using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Entities.Audit;
using RestaurantPOS.Domain.Entities.Devices;
using RestaurantPOS.Domain.Entities.Identity;
using RestaurantPOS.Domain.Entities.Tenancy;

namespace RestaurantPOS.Infrastructure.Persistence;

public sealed class CloudDbContext(DbContextOptions<CloudDbContext> options)
    : RestaurantPosDbContextBase(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<UserAccount> Users => Set<UserAccount>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Device> Devices => Set<Device>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CloudDbContext).Assembly,
            type => type.Namespace == typeof(CloudDbContext).Namespace + ".Configurations.Cloud");

        base.OnModelCreating(modelBuilder);
    }
}