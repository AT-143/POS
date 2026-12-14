using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;

namespace RestaurantPOS.Client.Services;

/// <summary>Polls branch KOT live feed for kitchen visibility (SignalR can replace this later).</summary>
public sealed class BranchLiveUpdateService(
    IBranchPosApiClient branchApi,
    IOptions<MobileClientOptions> options,
    ILogger<BranchLiveUpdateService> logger) : IMobileBackgroundWorker
{
    public event EventHandler<LiveKotUpdatedEventArgs>? LiveKotUpdated;

    public async Task StartAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var tickets = await branchApi.GetLiveKotAsync(stoppingToken).ConfigureAwait(false);
                LiveKotUpdated?.Invoke(this, new LiveKotUpdatedEventArgs(tickets));
            }
            catch (Exception ex)
            {
                logger.LogDebug(ex, "Live KOT poll skipped.");
            }

            await Task.Delay(TimeSpan.FromSeconds(options.Value.BranchPollIntervalSeconds), stoppingToken).ConfigureAwait(false);
        }
    }
}

public sealed class LiveKotUpdatedEventArgs(IReadOnlyList<Contracts.Printing.KotTicketSummaryDto> tickets) : EventArgs
{
    public IReadOnlyList<Contracts.Printing.KotTicketSummaryDto> Tickets { get; } = tickets;
}