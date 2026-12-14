using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RestaurantPOS.Infrastructure.Persistence;

public sealed class BranchDbContextFactory : IDesignTimeDbContextFactory<BranchDbContext>
{
    public BranchDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BranchDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5433;Database=restaurantpos_branch_design;Username=restaurantpos;Password=dev_password_change_me",
            builder => builder.MigrationsAssembly(typeof(BranchDbContext).Assembly.FullName));

        return new BranchDbContext(optionsBuilder.Options);
    }
}