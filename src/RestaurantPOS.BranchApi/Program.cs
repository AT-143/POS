using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Infrastructure.DependencyInjection;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRestaurantPosApplication(builder.Configuration, RestaurantPosHostRole.BranchApi);
builder.Services.AddRestaurantPosInfrastructure(builder.Configuration, InfrastructureDbProfile.Branch);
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
    await using (var schemaScope = app.Services.CreateAsyncScope())
    {
        await BranchDbSeed.EnsureSchemaAsync(
            schemaScope.ServiceProvider.GetRequiredService<BranchDbContext>()).ConfigureAwait(false);
    }
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("BranchDbSeed");
                await BranchDbSeed.SeedAsync(scope.ServiceProvider.GetRequiredService<BranchDbContext>(), logger).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("BranchDbSeed");
                logger.LogError(ex, "Branch database seed failed.");
            }
        });
    });
}

await app.RunAsync().ConfigureAwait(false);

public partial class Program;