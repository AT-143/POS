using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Contracts.Health;

namespace RestaurantPOS.Application.Hosting;

public static class WebApplicationExtensions
{
    public static WebApplication MapRestaurantPosEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapGet(
            "/health",
            (IOptions<RestaurantPosOptions> options, IHostEnvironment environment) =>
            {
                var health = new HealthResponse(
                    Status: "Healthy",
                    Service: options.Value.ServiceName,
                    Environment: environment.EnvironmentName,
                    TimestampUtc: DateTimeOffset.UtcNow);

                return Results.Ok(health);
            }).WithName("GetHealth");

        app.MapGet(
            "/api/v1/info",
            (IOptions<RestaurantPosOptions> options, IHostEnvironment environment) =>
            {
                var info = new ServiceInfoResponse(
                    Service: options.Value.ServiceName,
                    Version: typeof(WebApplicationExtensions).Assembly.GetName().Version?.ToString() ?? "0.0.0",
                    Role: options.Value.ServiceRole,
                    Environment: environment.EnvironmentName);

                return Results.Ok(info);
            }).WithName("GetServiceInfo");

        return app;
    }
}