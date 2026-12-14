using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.Tests;

public sealed class LocalOrderStoreTests
{
    [Fact]
    public async Task EnqueuePending_Increments_PendingCount()
    {
        await using var dbFactory = new TestLocalPosDbContextFactory();
        var store = new LocalOrderStore(dbFactory);

        await store.EnqueuePendingAsync("order.pay", "{}", "key-1");
        var count = await store.GetPendingCountAsync();

        Assert.Equal(1, count);
    }

}