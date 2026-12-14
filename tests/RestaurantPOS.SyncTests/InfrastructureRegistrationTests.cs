using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Infrastructure.DependencyInjection;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.SyncTests;

public sealed class InfrastructureRegistrationTests
{
    [Fact]
    public void Branch_Infrastructure_Registers_DbContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RestaurantPOS:ServiceName"] = "Test",
                ["RestaurantPOS:ServiceRole"] = "SyncWorker",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IHostEnvironment>(new TestHostEnvironment());
        services.AddSingleton<IConfiguration>(configuration);
        services.AddRestaurantPosApplication(configuration, RestaurantPosHostRole.SyncWorker);
        services.AddRestaurantPosInfrastructure(configuration, InfrastructureDbProfile.Branch);

        using var provider = services.BuildServiceProvider();
        var context = provider.GetService<BranchDbContext>();

        Assert.NotNull(context);
    }

    [Fact]
    public void SyncWorker_Registers_Heartbeat_HostedService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RestaurantPOS:ServiceName"] = "Test",
                ["RestaurantPOS:ServiceRole"] = "SyncWorker",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddRestaurantPosApplication(configuration, RestaurantPosHostRole.SyncWorker);

        var hosted = services
            .Where(descriptor => descriptor.ServiceType == typeof(IHostedService))
            .ToList();

        Assert.NotEmpty(hosted);
    }
}