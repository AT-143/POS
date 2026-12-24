using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Infrastructure.DependencyInjection;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);
NeonEnvFileLoader.ApplyTo(builder);

builder.Services.AddControllers();
builder.Services.AddRestaurantPosApplication(builder.Configuration, RestaurantPosHostRole.CloudApi);
builder.Services.AddRestaurantPosInfrastructure(builder.Configuration, InfrastructureDbProfile.Cloud);
builder.Services.AddRestaurantPosJwtAuthentication(builder.Configuration);
builder.Services.AddRestaurantPosApiDocumentation();
builder.Services.AddRestaurantPosFluentValidation();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseRestaurantPosApiDocumentation();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRestaurantPosEndpoints();

if (!app.Environment.IsEnvironment("Testing"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("CloudDbSeed");
                var seedOptions = scope.ServiceProvider.GetRequiredService<IOptions<CloudSeedOptions>>().Value;
                var cloudDb = scope.ServiceProvider.GetRequiredService<CloudDbContext>();
                var hostEnvironment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
                await CloudDbSeed.SeedAsync(cloudDb, logger, seedOptions).ConfigureAwait(false);
                await CloudDbSeed.SyncDevelopmentAdminPasswordAsync(
                        cloudDb,
                        seedOptions,
                        hostEnvironment.IsDevelopment(),
                        logger)
                    .ConfigureAwait(false);
                await BranchDbSeed.SeedAsync(scope.ServiceProvider.GetRequiredService<BranchDbContext>(), logger).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("CloudDbSeed");
                logger.LogError(ex, "Cloud database seed failed.");
            }
        });
    });
}

await app.RunAsync().ConfigureAwait(false);

public partial class Program;