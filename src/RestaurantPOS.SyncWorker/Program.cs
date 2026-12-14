using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Infrastructure.DependencyInjection;
using RestaurantPOS.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRestaurantPosApplication(RestaurantPosHostRole.SyncWorker);
builder.Services.AddRestaurantPosInfrastructure(builder.Configuration, InfrastructureDbProfile.Branch);

await builder.Build().RunAsync().ConfigureAwait(false);