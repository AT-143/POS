using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;

namespace RestaurantPOS.Client.Services;

public sealed class MobileApiEndpoints(
    IDeviceSettingsService settings,
    IOptions<MobileClientOptions> options) : IMobileApiEndpoints
{
    private string _branch = options.Value.BranchApiBaseUrl;
    private string _cloud = options.Value.CloudApiBaseUrl;

    public string BranchApiBaseUrl => string.IsNullOrWhiteSpace(_branch)
        ? options.Value.BranchApiBaseUrl
        : _branch.Trim().TrimEnd('/');

    public string CloudApiBaseUrl => string.IsNullOrWhiteSpace(_cloud)
        ? options.Value.CloudApiBaseUrl
        : _cloud.Trim().TrimEnd('/');

    public async Task LoadFromDeviceSettingsAsync(CancellationToken cancellationToken = default)
    {
        var branch = await settings.GetAsync("branch_api_url", cancellationToken).ConfigureAwait(false);
        var cloud = await settings.GetAsync("cloud_api_url", cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(branch))
        {
            _branch = branch;
        }

        if (!string.IsNullOrWhiteSpace(cloud))
        {
            _cloud = cloud;
        }
    }

    public async Task SaveAsync(string branchApiBaseUrl, string cloudApiBaseUrl, CancellationToken cancellationToken = default)
    {
        _branch = branchApiBaseUrl.Trim().TrimEnd('/');
        _cloud = cloudApiBaseUrl.Trim().TrimEnd('/');
        await settings.SetAsync("branch_api_url", _branch, cancellationToken).ConfigureAwait(false);
        await settings.SetAsync("cloud_api_url", _cloud, cancellationToken).ConfigureAwait(false);
    }
}