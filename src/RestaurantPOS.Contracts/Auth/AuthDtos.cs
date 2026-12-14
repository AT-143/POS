namespace RestaurantPOS.Contracts.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    Guid UserId,
    Guid OrganizationId,
    Guid? BranchId,
    IReadOnlyList<string> Permissions);

public sealed record DeviceRegistrationRequest(
    Guid OrganizationId,
    Guid BranchId,
    string DeviceKey,
    string Name,
    string Platform,
    string RegistrationCode);

public sealed record DeviceRegistrationResponse(
    Guid DeviceId,
    bool Registered,
    string Message);