using System.Net.Http.Json;
using FluentValidation;
using RestaurantPOS.Client.Validation;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Client.Services;

public interface IAuthApiClient
{
    Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<LoginResponse?> IssueLanAccessAsync(CancellationToken cancellationToken = default);

    Task<DeviceRegistrationResponse?> RegisterDeviceAsync(DeviceRegistrationRequest request, CancellationToken cancellationToken = default);
}

public sealed class AuthApiClient(IHttpClientFactory httpClientFactory) : IAuthApiClient
{
    private static readonly LoginRequestValidator LoginValidator = new();
    private static readonly DeviceRegistrationRequestValidator DeviceValidator = new();

    public async Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var request = new LoginRequest(email, password);
        await LoginValidator.ValidateAndThrowAsync(request, cancellationToken).ConfigureAwait(false);

        var client = httpClientFactory.CreateClient("CloudApi");
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<LoginResponse?> IssueLanAccessAsync(CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("CloudApi");
        var response = await client.PostAsync("/api/v1/auth/lan-access", content: null, cancellationToken)
            .ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }

    public async Task<DeviceRegistrationResponse?> RegisterDeviceAsync(
        DeviceRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        await DeviceValidator.ValidateAndThrowAsync(request, cancellationToken).ConfigureAwait(false);

        var client = httpClientFactory.CreateClient("CloudApi");
        var response = await client.PostAsJsonAsync("/api/v1/auth/devices/register", request, cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<DeviceRegistrationResponse>(cancellationToken).ConfigureAwait(false)
            : null;
    }
}