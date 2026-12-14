using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Client.Session;

public sealed class ApiSession : IApiSession
{
    public string? AccessToken { get; private set; }

    public string? RefreshToken { get; private set; }

    public Guid? UserId { get; private set; }

    public Guid? OrganizationId { get; private set; }

    public Guid? BranchId { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);

    public void ApplyLogin(LoginResponse response)
    {
        AccessToken = response.AccessToken;
        RefreshToken = response.RefreshToken;
        UserId = response.UserId;
        OrganizationId = response.OrganizationId;
        BranchId = response.BranchId;
    }

    public void SetBranch(Guid organizationId, Guid branchId)
    {
        OrganizationId = organizationId;
        BranchId = branchId;
    }

    public void Restore(string accessToken, string? refreshToken, Guid? userId, Guid? organizationId, Guid? branchId)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        UserId = userId;
        OrganizationId = organizationId;
        BranchId = branchId;
    }

    public void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
        UserId = null;
        OrganizationId = null;
        BranchId = null;
    }
}