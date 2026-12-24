using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Services;

namespace RestaurantPOS.Client.Session;

public static class MobileSessionBootstrap
{
    public static async Task<bool> TryLanEntryAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var options = services.GetRequiredService<IOptions<MobileClientOptions>>().Value;
        if (!options.GrantAccessWhenApisHealthy)
        {
            return false;
        }

        var session = services.GetRequiredService<IApiSession>();
        if (session.IsAuthenticated)
        {
            return true;
        }

        var endpoints = services.GetRequiredService<IMobileApiEndpoints>();
        await endpoints.LoadFromDeviceSettingsAsync(cancellationToken).ConfigureAwait(false);

        var health = services.GetRequiredService<IMobileApiHealthService>();
        if (!await health.AreBothApisHealthyAsync(cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        var auth = services.GetRequiredService<IAuthApiClient>();
        var response = await auth.IssueLanAccessAsync(cancellationToken).ConfigureAwait(false);
        if (response is null)
        {
            return false;
        }

        await PersistLoginAsync(services, response, cancellationToken).ConfigureAwait(false);
        return true;
    }

    public static async Task PersistLoginAsync(
        IServiceProvider services,
        Contracts.Auth.LoginResponse response,
        CancellationToken cancellationToken)
    {
        var session = services.GetRequiredService<IApiSession>();
        var settings = services.GetRequiredService<IDeviceSettingsService>();
        session.ApplyLogin(response);

        await settings.SetAsync("access_token", response.AccessToken, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(response.RefreshToken))
        {
            await settings.SetAsync("refresh_token", response.RefreshToken, cancellationToken).ConfigureAwait(false);
        }

        if (response.BranchId is Guid branchId)
        {
            await settings.SetAsync("branch_id", branchId.ToString(), cancellationToken).ConfigureAwait(false);
        }
    }
}