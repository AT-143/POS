using RestaurantPOS.Analytics.DateRanges;
using RestaurantPOS.Contracts.Analytics;
using Xunit;

namespace RestaurantPOS.Analytics.Tests;

public sealed class AnalyticsDateRangeComparisonTests
{
    [Fact]
    public void This_month_vs_previous_month_comparison()
    {
        var utcNow = new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);
        var current = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.CurrentMonth, utcNow, "Asia/Kolkata", DayOfWeek.Monday);
        var compare = AnalyticsDateRangeResolver.ResolveComparisonRange(
            AnalyticsComparisonMode.ThisMonthVsPreviousMonth,
            current,
            utcNow,
            "Asia/Kolkata",
            DayOfWeek.Monday);

        Assert.Equal(new DateOnly(2026, 5, 1), compare.LocalStart);
        Assert.Equal(new DateOnly(2026, 5, 31), compare.LocalEnd);
    }

    [Fact]
    public void Last10_vs_preceding10_comparison()
    {
        var utcNow = new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);
        var current = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.Last10Days, utcNow, "Asia/Kolkata", DayOfWeek.Monday);
        var compare = AnalyticsDateRangeResolver.ResolveComparisonRange(
            AnalyticsComparisonMode.Last10VsPreceding10,
            current,
            utcNow,
            "Asia/Kolkata",
            DayOfWeek.Monday);

        Assert.Equal(new DateOnly(2026, 5, 27), compare.LocalStart);
        Assert.Equal(new DateOnly(2026, 6, 5), compare.LocalEnd);
    }

    [Fact]
    public void Current_week_starts_on_monday()
    {
        var utcNow = new DateTimeOffset(2026, 6, 18, 0, 0, 0, TimeSpan.Zero); // Thursday
        var range = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.CurrentWeek, utcNow, "UTC", DayOfWeek.Monday);
        Assert.Equal(new DateOnly(2026, 6, 15), range.LocalStart);
        Assert.Equal(new DateOnly(2026, 6, 21), range.LocalEnd);
    }
}