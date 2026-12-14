namespace RestaurantPOS.Client.Services;

public interface IMobileBackgroundWorker
{
    Task StartAsync(CancellationToken cancellationToken);
}