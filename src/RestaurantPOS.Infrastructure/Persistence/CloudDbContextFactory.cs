using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RestaurantPOS.Infrastructure.Persistence;

public sealed class CloudDbContextFactory : IDesignTimeDbContextFactory<CloudDbContext>
{
    public CloudDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CloudDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=restaurantpos_cloud_design;Username=restaurantpos;Password=dev_password_change_me",
            builder => builder.MigrationsAssembly(typeof(CloudDbContext).Assembly.FullName));

        return new CloudDbContext(optionsBuilder.Options);
    }
}