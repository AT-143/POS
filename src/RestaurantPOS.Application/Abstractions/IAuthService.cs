using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Application.Abstractions;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<LoginResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

    Task<DeviceRegistrationResponse> RegisterDeviceAsync(
        DeviceRegistrationRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Development/LAN only — issue a token when APIs are reachable without a password.</summary>
    Task<LoginResponse> IssueLanAccessAsync(CancellationToken cancellationToken = default);
}