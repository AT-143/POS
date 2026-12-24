using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Persistence;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;

namespace RestaurantPOS.Client.DependencyInjection;

public static class ClientServiceCollectionExtensions
{
    public static IServiceCollection AddRestaurantPosMobileClient(
        this IServiceCollection services,
        Action<MobileClientOptions>? configure = null)
    {
        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.AddSingleton<IApiSession, ApiSession>();
        services.AddSingleton<IConnectionStatusService, ConnectionStatusService>();
        services.AddSingleton<ILocalOrderStore, LocalOrderStore>();
        services.AddSingleton<IDeviceSettingsService, DeviceSettingsService>();
        services.AddSingleton<IMobileApiEndpoints, MobileApiEndpoints>();
        services.AddSingleton<IMobileApiHealthService, MobileApiHealthService>();
        services.AddTransient<BranchApiRoutingHandler>();
        services.AddTransient<CloudApiRoutingHandler>();
        services.AddSingleton<IGstBillComposer, GstBillComposer>();
        services.AddSingleton<ICatalogService, CatalogService>();

        services.AddTransient<ICloudCatalogApiClient, CloudCatalogApiClient>();
        services.AddTransient<IAuthApiClient, AuthApiClient>();
        services.AddTransient<ITenancyApiClient, TenancyApiClient>();
        services.AddTransient<IBranchPosApiClient, BranchPosApiClient>();

        services.AddHttpClient("BranchApi", client => client.Timeout = TimeSpan.FromSeconds(12))
            .AddHttpMessageHandler<BranchApiRoutingHandler>();

        services.AddHttpClient("CloudApi", client => client.Timeout = TimeSpan.FromSeconds(12))
            .AddHttpMessageHandler<CloudApiRoutingHandler>();

        services.AddSingleton<ConnectivityMonitorService>();
        services.AddSingleton<BackgroundSyncService>();
        services.AddSingleton<BranchLiveUpdateService>();
        services.AddSingleton<IEnumerable<IMobileBackgroundWorker>>(provider => new IMobileBackgroundWorker[]
        {
            provider.GetRequiredService<ConnectivityMonitorService>(),
            provider.GetRequiredService<BackgroundSyncService>(),
            provider.GetRequiredService<BranchLiveUpdateService>(),
        });

        return services;
    }

    public static IServiceCollection AddRestaurantPosMobileSqlite(this IServiceCollection services, string databasePath)
    {
        services.AddDbContext<MobilePosDbContext>(
            options => options.UseSqlite($"Data Source={databasePath}"),
            contextLifetime: ServiceLifetime.Singleton,
            optionsLifetime: ServiceLifetime.Singleton);
        return services;
    }
}