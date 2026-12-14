using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Desktop.Services;

public interface IAuthClient
{
    Task<LoginResponse?> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}