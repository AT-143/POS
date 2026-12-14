using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RestaurantPOS.BranchApi;
using RestaurantPOS.CloudApi;
using RestaurantPOS.Contracts.Health;
using RestaurantPOS.IntegrationTests.Infrastructure;

namespace RestaurantPOS.IntegrationTests;

public sealed class ApiHealthEndpointTests : IAsyncLifetime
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
    public async Task CloudApi_Health_Returns_Healthy_Response()
    {
        using var client = _cloudFactory.CreateClient();
        var response = await client.GetFromJsonAsync<HealthResponse>("/health");
        Assert.NotNull(response);
        Assert.Equal("Healthy", response.Status);
    }

    [Fact]
    public async Task BranchApi_Health_Returns_Healthy_Response()
    {
        using var client = _branchFactory.CreateClient();
        var response = await client.GetFromJsonAsync<HealthResponse>("/health");
        Assert.NotNull(response);
        Assert.Equal("Healthy", response.Status);
    }
}