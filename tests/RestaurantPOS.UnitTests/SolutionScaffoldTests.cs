using RestaurantPOS.Application.Configuration;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.UnitTests;

public sealed class SolutionScaffoldTests
{
    [Fact]
    public void SyncStatus_Defines_Expected_Values()
    {
        Assert.Equal(0, (int)SyncStatus.Pending);
        Assert.True(Enum.IsDefined(SyncStatus.Synchronized));
    }

    [Fact]
    public void RestaurantPosOptions_SectionName_Is_RestaurantPOS()
    {
        Assert.Equal("RestaurantPOS", RestaurantPosOptions.SectionName);
    }
}