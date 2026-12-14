using RestaurantPOS.Client.Services;
using Xunit;

namespace RestaurantPOS.Client.Tests;

public sealed class ConnectionIndicatorTests
{
    [Fact]
    public void Status_service_maps_fully_synchronized_label()
    {
        var status = new ConnectionStatusService();
        status.Update(ConnectionIndicatorState.FullySynchronized, 0);
        Assert.Contains("Fully synchronized", status.StatusLabel, StringComparison.OrdinalIgnoreCase);
    }
}