using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Application.HostedServices;
using RestaurantPOS.Application.Hosting;

namespace RestaurantPOS.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddRestaurantPosApplication(
        this IServiceCollection services,
        IConfiguration configuration,
        RestaurantPosHostRole hostRole)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<RestaurantPosOptions>()
            .Bind(configuration.GetSection(RestaurantPosOptions.SectionName))
            .PostConfigure(options =>
            {
                if (string.Equals(options.ServiceRole, "Unspecified", StringComparison.Ordinal))
                {
                    options.ServiceRole = hostRole.ToString();
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CloudSeedOptions>()
            .Bind(configuration.GetSection(CloudSeedOptions.SectionName));

        if (hostRole is RestaurantPosHostRole.SyncWorker or RestaurantPosHostRole.PrintWorker)
        {
            services.AddHostedService<WorkerHeartbeatHostedService>();
        }

        return services;
    }

    public static IHostApplicationBuilder AddRestaurantPosApplication(
        this IHostApplicationBuilder builder,
        RestaurantPosHostRole hostRole)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.Services.AddRestaurantPosApplication(builder.Configuration, hostRole);
        return builder;
    }
}