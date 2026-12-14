using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Client.Session;

public interface IApiSession
{
    string? AccessToken { get; }

    string? RefreshToken { get; }

    Guid? UserId { get; }

    Guid? OrganizationId { get; }

    Guid? BranchId { get; }

    bool IsAuthenticated { get; }

    void ApplyLogin(LoginResponse response);

    void Restore(string accessToken, string? refreshToken, Guid? userId, Guid? organizationId, Guid? branchId);

    void SetBranch(Guid organizationId, Guid branchId);

    void Clear();
}