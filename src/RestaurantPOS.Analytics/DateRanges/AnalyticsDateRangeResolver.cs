using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Analytics.DateRanges;

/// <summary>
/// Resolves local calendar presets to UTC ranges using inclusive start and exclusive end boundaries.
/// </summary>
public static class AnalyticsDateRangeResolver
{
    public static UtcDateRangeDto Resolve(
        AnalyticsDatePreset preset,
        DateTimeOffset utcNow,
        string timeZoneId,
        DayOfWeek weekStartsOn,
        DateOnly? customFrom = null,
        DateOnly? customTo = null)
    {
        var zone = ResolveTimeZone(timeZoneId);
        var localNow = TimeZoneInfo.ConvertTime(utcNow, zone);
        var today = DateOnly.FromDateTime(localNow.DateTime);

        var (localStart, localEndExclusive) = preset switch
        {
            AnalyticsDatePreset.Today => (today, today.AddDays(1)),
            AnalyticsDatePreset.Yesterday => (today.AddDays(-1), today),
            AnalyticsDatePreset.Last7Days => (today.AddDays(-6), today.AddDays(1)),
            AnalyticsDatePreset.Last10Days => (today.AddDays(-9), today.AddDays(1)),
            AnalyticsDatePreset.Last15Days => (today.AddDays(-14), today.AddDays(1)),
            AnalyticsDatePreset.Last30Days => (today.AddDays(-29), today.AddDays(1)),
            AnalyticsDatePreset.CurrentWeek => CurrentWeek(today, weekStartsOn, 0),
            AnalyticsDatePreset.PreviousWeek => CurrentWeek(today, weekStartsOn, -1),
            AnalyticsDatePreset.CurrentMonth => (new DateOnly(today.Year, today.Month, 1), new DateOnly(today.Year, today.Month, 1).AddMonths(1)),
            AnalyticsDatePreset.PreviousMonth => PreviousMonth(today),
            AnalyticsDatePreset.CurrentYear => (new DateOnly(today.Year, 1, 1), new DateOnly(today.Year + 1, 1, 1)),
            AnalyticsDatePreset.PreviousYear => (new DateOnly(today.Year - 1, 1, 1), new DateOnly(today.Year, 1, 1)),
            AnalyticsDatePreset.Custom => ResolveCustom(customFrom, customTo),
            _ => (today, today.AddDays(1)),
        };

        return ToUtcRange(localStart, localEndExclusive, zone, timeZoneId);
    }

    public static UtcDateRangeDto ResolveComparisonRange(
        AnalyticsComparisonMode mode,
        UtcDateRangeDto current,
        DateTimeOffset utcNow,
        string timeZoneId,
        DayOfWeek weekStartsOn)
    {
        var zone = ResolveTimeZone(timeZoneId);
        var currentLocalStart = current.LocalStart;
        var currentLocalEndInclusive = current.LocalEnd;

        var (compareStart, compareEndExclusive) = mode switch
        {
            AnalyticsComparisonMode.PreviousPeriod => PreviousPeriod(currentLocalStart, currentLocalEndInclusive),
            AnalyticsComparisonMode.Last10VsPreceding10 => (currentLocalStart.AddDays(-10), currentLocalStart),
            AnalyticsComparisonMode.ThisMonthVsPreviousMonth => PreviousMonth(DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utcNow, zone).DateTime)),
            AnalyticsComparisonMode.ThisYearVsPreviousYear =>
                (new DateOnly(currentLocalStart.Year - 1, 1, 1), new DateOnly(currentLocalStart.Year, 1, 1)),
            _ => (currentLocalStart, currentLocalStart),
        };

        if (mode == AnalyticsComparisonMode.None)
        {
            return current;
        }

        return ToUtcRange(compareStart, compareEndExclusive, zone, timeZoneId);
    }

    private static (DateOnly Start, DateOnly EndExclusive) ResolveCustom(DateOnly? from, DateOnly? to)
    {
        if (from is null || to is null)
        {
            throw new ArgumentException("Custom preset requires CustomFromLocal and CustomToLocal.");
        }

        if (to < from)
        {
            throw new ArgumentException("Custom range end must be on or after start.");
        }

        return (from.Value, to.Value.AddDays(1));
    }

    private static (DateOnly Start, DateOnly EndExclusive) PreviousMonth(DateOnly anchor)
    {
        var firstThisMonth = new DateOnly(anchor.Year, anchor.Month, 1);
        var firstPrevMonth = firstThisMonth.AddMonths(-1);
        return (firstPrevMonth, firstThisMonth);
    }

    private static (DateOnly Start, DateOnly EndExclusive) PreviousPeriod(DateOnly start, DateOnly endInclusive)
    {
        var days = endInclusive.DayNumber - start.DayNumber + 1;
        var compareEnd = start;
        var compareStart = start.AddDays(-days);
        return (compareStart, compareEnd);
    }

    private static (DateOnly Start, DateOnly EndExclusive) CurrentWeek(DateOnly today, DayOfWeek weekStartsOn, int weekOffset)
    {
        var delta = ((7 + (today.DayOfWeek - weekStartsOn)) % 7);
        var weekStart = today.AddDays(-delta).AddDays(weekOffset * 7);
        return (weekStart, weekStart.AddDays(7));
    }

    private static UtcDateRangeDto ToUtcRange(
        DateOnly localStart,
        DateOnly localEndExclusive,
        TimeZoneInfo zone,
        string timeZoneId)
    {
        var startUtc = ToUtc(localStart, zone);
        var endUtc = ToUtc(localEndExclusive, zone);
        var localEndInclusive = localEndExclusive.AddDays(-1);
        return new UtcDateRangeDto(startUtc, endUtc, timeZoneId, localStart, localEndInclusive);
    }

    private static DateTimeOffset ToUtc(DateOnly localDate, TimeZoneInfo zone)
    {
        var unspecified = DateTime.SpecifyKind(localDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(unspecified, zone));
    }

    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
    }
}