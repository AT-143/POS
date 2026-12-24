using System.Net.Http.Json;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Desktop.Services;

public sealed class AuthClient(IHttpClientFactory httpClientFactory) : IAuthClient
{
    public async Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = httpClientFactory.CreateClient("CloudApi");
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(normalizedEmail, password), cancellationToken)
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }
}