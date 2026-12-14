using RestaurantPOS.Client.Services;

namespace RestaurantPOS.Android.Services;

public sealed class MobileWorkerCoordinator(IEnumerable<IMobileBackgroundWorker> workers) : IDisposable
{
    private readonly CancellationTokenSource _cancellation = new();

    public void Start()
    {
        foreach (var worker in workers)
        {
            _ = worker.StartAsync(_cancellation.Token);
        }
    }

    public void Dispose() => _cancellation.Cancel();
}