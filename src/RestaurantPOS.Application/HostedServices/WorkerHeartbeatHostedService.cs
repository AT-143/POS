using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Application.Configuration;

namespace RestaurantPOS.Application.HostedServices;

/// <summary>
/// Confirms worker host, DI, logging, and configuration are active. Replaced by real workers in later milestones.
/// </summary>
public sealed class WorkerHeartbeatHostedService(
    ILogger<WorkerHeartbeatHostedService> logger,
    IOptions<RestaurantPosOptions> options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var startupMessage =
            $"RestaurantPOS worker started: {options.Value.ServiceName} ({options.Value.ServiceRole})";

        logger.LogInformation("{Message}", startupMessage);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("RestaurantPOS worker stopping.");
        }
    }
}