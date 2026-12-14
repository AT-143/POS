using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Seed;

namespace RestaurantPOS.IntegrationTests.Infrastructure;

public sealed class CloudApiTestFactory : WebApplicationFactory<RestaurantPOS.CloudApi.CloudApiEntryPoint>
{
    private readonly string _databaseName = $"cloud-tests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Testing:SqliteDatabasePath"] = $"{_databaseName}.db",
                ["ConnectionStrings:CloudDatabase"] = string.Empty,
                ["Jwt:Issuer"] = "RestaurantPOS",
                ["Jwt:Audience"] = "RestaurantPOS.Clients",
                ["Jwt:SigningKey"] = "dev-only-signing-key-change-in-production-32chars-min",
                ["Jwt:AccessTokenMinutes"] = "120",
                ["Jwt:RefreshTokenDays"] = "14",
                ["RestaurantPOS:ServiceName"] = "RestaurantPOS.CloudApi",
                ["RestaurantPOS:ServiceRole"] = "CloudApi",
            });
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CloudDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("CloudTests");
        await CloudDbSeed.SeedAsync(dbContext, logger, CloudSeedOptions.IntegrationTestDefaults).ConfigureAwait(false);
    }
}

public sealed class BranchApiTestFactory : WebApplicationFactory<RestaurantPOS.BranchApi.BranchApiEntryPoint>
{
    private readonly string _databaseName = $"branch-tests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Testing:SqliteDatabasePath"] = $"{_databaseName}.db",
                ["ConnectionStrings:BranchDatabase"] = string.Empty,
                ["Jwt:Issuer"] = "RestaurantPOS",
                ["Jwt:Audience"] = "RestaurantPOS.Clients",
                ["Jwt:SigningKey"] = "dev-only-signing-key-change-in-production-32chars-min",
                ["Jwt:AccessTokenMinutes"] = "120",
                ["Jwt:RefreshTokenDays"] = "14",
                ["RestaurantPOS:ServiceName"] = "RestaurantPOS.BranchApi",
                ["RestaurantPOS:ServiceRole"] = "BranchApi",
            });
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BranchDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("BranchTests");
        await BranchDbSeed.SeedAsync(dbContext, logger).ConfigureAwait(false);
    }
}