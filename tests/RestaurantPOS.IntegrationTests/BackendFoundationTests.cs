using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RestaurantPOS.Contracts.Auth;
using RestaurantPOS.Contracts.Catalog;
using RestaurantPOS.Contracts.Tenancy;
using RestaurantPOS.Domain.Constants;
using RestaurantPOS.IntegrationTests.Infrastructure;

namespace RestaurantPOS.IntegrationTests;

public sealed class BackendFoundationTests : IAsyncLifetime
{
    private readonly CloudApiTestFactory _cloudFactory = new();
    private readonly BranchApiTestFactory _branchFactory = new();

    public async Task InitializeAsync()
    {
        await _cloudFactory.InitializeAsync().ConfigureAwait(false);
        await _branchFactory.InitializeAsync().ConfigureAwait(false);
    }

    public async Task DisposeAsync()
    {
        await _cloudFactory.DisposeAsync().ConfigureAwait(false);
        await _branchFactory.DisposeAsync().ConfigureAwait(false);
    }

    [Fact]
    public async Task Auth_Login_Returns_Tokens_For_Seeded_Admin()
    {
        using var client = _cloudFactory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("admin@demo.local", "Password123!")).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>().ConfigureAwait(false);

        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(payload.RefreshToken));
        Assert.Equal(SeedIds.AdminUserId, payload.UserId);
        Assert.Contains(PermissionCodes.CatalogWrite, payload.Permissions);
    }

    [Fact]
    public async Task Auth_Refresh_Rotates_Tokens()
    {
        using var client = _cloudFactory.CreateClient();
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("admin@demo.local", "Password123!")).ConfigureAwait(false);

        var loginPayload = await login.Content.ReadFromJsonAsync<LoginResponse>().ConfigureAwait(false);
        Assert.NotNull(loginPayload);

        var refresh = await client.PostAsJsonAsync(
            "/api/v1/auth/refresh",
            new RefreshTokenRequest(loginPayload.RefreshToken)).ConfigureAwait(false);

        refresh.EnsureSuccessStatusCode();
        var refreshPayload = await refresh.Content.ReadFromJsonAsync<LoginResponse>().ConfigureAwait(false);

        Assert.NotNull(refreshPayload);
        Assert.NotEqual(loginPayload.RefreshToken, refreshPayload.RefreshToken);
        Assert.False(string.IsNullOrWhiteSpace(refreshPayload.AccessToken));
    }

    [Fact]
    public async Task Device_Registration_Accepts_Dev_Code()
    {
        using var client = _cloudFactory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/devices/register",
            new DeviceRegistrationRequest(
                SeedIds.OrganizationId,
                SeedIds.BranchId,
                "TEST-DEVICE-001",
                "Integration Test Terminal",
                "Windows",
                "DEV-REGISTER")).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<DeviceRegistrationResponse>().ConfigureAwait(false);
        Assert.NotNull(payload);
        Assert.True(payload.Registered);
    }

    [Fact]
    public async Task Cloud_Organizations_List_Requires_Authorization()
    {
        using var client = _cloudFactory.CreateClient();
        var unauthorized = await client.GetAsync($"/api/v1/organizations").ConfigureAwait(false);
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        var token = await LoginAsync(client).ConfigureAwait(false);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var authorized = await client.GetAsync("/api/v1/organizations").ConfigureAwait(false);
        authorized.EnsureSuccessStatusCode();

        var organizations = await authorized.Content.ReadFromJsonAsync<List<OrganizationDto>>().ConfigureAwait(false);
        Assert.NotNull(organizations);
        Assert.NotEmpty(organizations);
    }

    [Fact]
    public async Task Branch_Categories_Crud_Works_With_Branch_Scoped_Jwt()
    {
        using var client = _branchFactory.CreateClient();
        var token = await LoginAsync(_cloudFactory.CreateClient()).ConfigureAwait(false);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var create = await client.PostAsJsonAsync(
            "/api/v1/categories",
            new CreateCategoryRequest("Beverages", 2)).ConfigureAwait(false);

        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CategoryDto>().ConfigureAwait(false);
        Assert.NotNull(created);
        Assert.Equal("Beverages", created.Name);

        var list = await client.GetAsync("/api/v1/categories").ConfigureAwait(false);
        list.EnsureSuccessStatusCode();
        var categories = await list.Content.ReadFromJsonAsync<List<CategoryDto>>().ConfigureAwait(false);
        Assert.Contains(categories!, category => category.Id == created.Id);
    }

    [Fact]
    public async Task Branch_Resource_Endpoints_Expose_Sync_Outbox()
    {
        using var client = _branchFactory.CreateClient();
        var token = await LoginAsync(_cloudFactory.CreateClient()).ConfigureAwait(false);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("/api/v1/resources/sync-outbox").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        Assert.True(JsonDocument.Parse(json).RootElement.ValueKind == JsonValueKind.Array);
    }

    private static async Task<string> LoginAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("admin@demo.local", "Password123!")).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>().ConfigureAwait(false);
        return payload!.AccessToken;
    }
}