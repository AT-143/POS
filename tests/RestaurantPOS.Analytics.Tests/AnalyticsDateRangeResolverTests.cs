using RestaurantPOS.Analytics.DateRanges;
using RestaurantPOS.Contracts.Analytics;
using Xunit;

namespace RestaurantPOS.Analytics.Tests;

public sealed class AnalyticsDateRangeResolverTests
{
    private const string Tz = "Asia/Kolkata";

    [Theory]
    [InlineData(AnalyticsDatePreset.Today, "2026-06-15", "2026-06-15")]
    [InlineData(AnalyticsDatePreset.Yesterday, "2026-06-14", "2026-06-14")]
    [InlineData(AnalyticsDatePreset.Last7Days, "2026-06-09", "2026-06-15")]
    [InlineData(AnalyticsDatePreset.Last10Days, "2026-06-06", "2026-06-15")]
    [InlineData(AnalyticsDatePreset.Last15Days, "2026-06-01", "2026-06-15")]
    [InlineData(AnalyticsDatePreset.Last30Days, "2026-05-17", "2026-06-15")]
  public void Presets_resolve_inclusive_local_start_and_end(AnalyticsDatePreset preset, string expectedStart, string expectedEnd)
    {
        var utcNow = new DateTimeOffset(2026, 6, 15, 10, 30, 0, TimeSpan.Zero);
        var range = AnalyticsDateRangeResolver.Resolve(preset, utcNow, Tz, DayOfWeek.Monday);

        Assert.Equal(DateOnly.Parse(expectedStart), range.LocalStart);
        Assert.Equal(DateOnly.Parse(expectedEnd), range.LocalEnd);
        Assert.True(range.StartUtcInclusive < range.EndUtcExclusive);
    }

    [Fact]
    public void Custom_range_uses_inclusive_dates()
    {
        var utcNow = DateTimeOffset.UtcNow;
        var range = AnalyticsDateRangeResolver.Resolve(
            AnalyticsDatePreset.Custom,
            utcNow,
            Tz,
            DayOfWeek.Monday,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 1, 31));

        Assert.Equal(new DateOnly(2026, 1, 1), range.LocalStart);
        Assert.Equal(new DateOnly(2026, 1, 31), range.LocalEnd);
    }

    [Fact]
    public void Current_month_bounds()
    {
        var utcNow = new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);
        var range = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.CurrentMonth, utcNow, Tz, DayOfWeek.Monday);
        Assert.Equal(new DateOnly(2026, 6, 1), range.LocalStart);
        Assert.Equal(new DateOnly(2026, 6, 30), range.LocalEnd);
    }

    [Fact]
    public void Previous_year_bounds()
    {
        var utcNow = new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);
        var range = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.PreviousYear, utcNow, Tz, DayOfWeek.Monday);
        Assert.Equal(new DateOnly(2025, 1, 1), range.LocalStart);
        Assert.Equal(new DateOnly(2025, 12, 31), range.LocalEnd);
    }

    [Fact]
    public void Previous_period_comparison_has_same_length()
    {
        var current = AnalyticsDateRangeResolver.Resolve(AnalyticsDatePreset.Last10Days, new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero), Tz, DayOfWeek.Monday);
        var compare = AnalyticsDateRangeResolver.ResolveComparisonRange(
            AnalyticsComparisonMode.PreviousPeriod,
            current,
            new DateTimeOffset(2026, 6, 15, 0, 0, 0, TimeSpan.Zero),
            Tz,
            DayOfWeek.Monday);

        var currentDays = current.LocalEnd.DayNumber - current.LocalStart.DayNumber + 1;
        var compareDays = compare.LocalEnd.DayNumber - compare.LocalStart.DayNumber + 1;
        Assert.Equal(currentDays, compareDays);
    }
}