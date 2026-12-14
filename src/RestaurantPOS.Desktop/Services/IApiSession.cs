namespace RestaurantPOS.Desktop.Services;

public interface IApiSession
{
    string? AccessToken { get; }

    string? RefreshToken { get; }

    bool IsAuthenticated { get; }

    void SetTokens(string accessToken, string? refreshToken);

    void Clear();
}