using RestaurantPOS.Application.DependencyInjection;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Infrastructure.DependencyInjection;
using RestaurantPOS.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.AddRestaurantPosApplication(RestaurantPosHostRole.PrintWorker);
builder.Services.AddRestaurantPosInfrastructure(builder.Configuration, InfrastructureDbProfile.Branch);
builder.Services.AddHostedService<RestaurantPOS.Infrastructure.HostedServices.PrintQueueHostedService>();

await builder.Build().RunAsync().ConfigureAwait(false);