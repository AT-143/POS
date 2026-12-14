using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RestaurantPOS.Application.Abstractions.Printing;

namespace RestaurantPOS.Infrastructure.HostedServices;

public sealed class PrintQueueHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<PrintQueueHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Print queue processor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var queue = scope.ServiceProvider.GetRequiredService<IPrintQueueService>();
                var processed = await queue.ProcessNextBatchAsync(10, stoppingToken).ConfigureAwait(false);
                if (processed > 0)
                {
                    logger.LogInformation("Processed {Count} print jobs.", processed);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Print queue processing error.");
            }

            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken).ConfigureAwait(false);
        }
    }
}