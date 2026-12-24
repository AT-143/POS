namespace RestaurantPOS.Client.Services;

public interface IMobileApiEndpoints
{
    string BranchApiBaseUrl { get; }

    string CloudApiBaseUrl { get; }

    Task LoadFromDeviceSettingsAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(string branchApiBaseUrl, string cloudApiBaseUrl, CancellationToken cancellationToken = default);
}