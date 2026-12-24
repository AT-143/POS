using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Health;
using RestaurantPOS.Application.Hosting;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

/// <summary>
/// Signs in to the embedded Cloud API using credentials from <c>.env.local</c> so Neon sync works without cashier login UI.</summary>
public interface ICloudSessionBootstrap
{
    Task<bool> EnsureSignedInAsync(CancellationToken cancellationToken = default);
}

public sealed class CloudSessionBootstrap(
    IHttpClientFactory httpClientFactory,
    IAuthClient authClient,
    IApiSession session,
    IOptions<DesktopOptions> options,
    ILogger<CloudSessionBootstrap> logger) : ICloudSessionBootstrap
{
    public async Task<bool> EnsureSignedInAsync(CancellationToken cancellationToken = default)
    {
        if (session.IsAuthenticated)
        {
            return true;
        }

        var desktop = options.Value;
        if (!desktop.UseCloudMenuAndBills || desktop.UseSampleCatalog)
        {
            return false;
        }

        var (email, password) = ResolveCredentials(desktop);
        email = email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Cloud auto sign-in skipped — set RESTAURANTPOS_SEED_ADMIN_EMAIL and RESTAURANTPOS_SEED_ADMIN_PASSWORD in POS\\.env.local.");
            return false;
        }

        if (!await WaitForCloudApiAsync(cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        try
        {
            var response = await authClient.LoginAsync(email, password, cancellationToken).ConfigureAwait(false);
            if (response is null)
            {
                logger.LogWarning(
                    "Cloud login failed for {Email}. Check RESTAURANTPOS_SEED_ADMIN_PASSWORD in .env.local matches the Neon admin user.",
                    email);
                return false;
            }

            session.SetTokens(response.AccessToken, response.RefreshToken);
            var target = NeonEnvFileLoader.UsesLocalDevelopmentDataStore ? "local cloud API" : "Neon cloud";
            logger.LogInformation("Cloud API session ready for {Target} sync ({Email}).", target, email);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Cloud auto sign-in failed for {Email}.", email);
            return false;
        }
    }

    private static (string Email, string Password) ResolveCredentials(DesktopOptions desktop)
    {
        // Cloned Neon in local Postgres uses real admin users from POS\.env.local — not admin@demo.local.
        if (!string.IsNullOrWhiteSpace(desktop.CloudSyncEmail) && !string.IsNullOrWhiteSpace(desktop.CloudSyncPassword))
        {
            return (
                desktop.CloudSyncEmail.Trim(),
                NeonEnvFileLoader.SanitizeEnvValue("RESTAURANTPOS_SEED_ADMIN_PASSWORD", desktop.CloudSyncPassword));
        }

        var email = Environment.GetEnvironmentVariable("RESTAURANTPOS_SYNC_EMAIL")
            ?? Environment.GetEnvironmentVariable("RESTAURANTPOS_SEED_ADMIN_EMAIL")
            ?? string.Empty;
        var password = NeonEnvFileLoader.SanitizeEnvValue(
            "RESTAURANTPOS_SEED_ADMIN_PASSWORD",
            Environment.GetEnvironmentVariable("RESTAURANTPOS_SYNC_PASSWORD")
            ?? Environment.GetEnvironmentVariable("RESTAURANTPOS_SEED_ADMIN_PASSWORD")
            ?? string.Empty);
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            return (email, password);
        }

        if (desktop.DemoAutoSignIn)
        {
            return (desktop.DemoLoginEmail, desktop.DemoLoginPassword);
        }

        return (string.Empty, string.Empty);
    }

    private async Task<bool> WaitForCloudApiAsync(CancellationToken cancellationToken)
    {
        var deadline = DateTimeOffset.UtcNow.AddMinutes(2);
        while (DateTimeOffset.UtcNow < deadline && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                var client = httpClientFactory.CreateClient("CloudApi");
                var health = await client.GetFromJsonAsync<HealthResponse>("/health", cancellationToken)
                    .ConfigureAwait(false);
                if (health?.Status == "Healthy")
                {
                    return true;
                }
            }
            catch
            {
                // embedded cloud may still be starting
            }

            try
            {
                await Task.Delay(500, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }

        return false;
    }
}