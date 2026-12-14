namespace RestaurantPOS.Desktop.Services;

public sealed class ApiSession : IApiSession
{
    public string? AccessToken { get; private set; }

    public string? RefreshToken { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

    public void SetTokens(string accessToken, string? refreshToken)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
    }

    public void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
    }
}