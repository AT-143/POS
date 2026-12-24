namespace RestaurantPOS.Desktop.Services;

public readonly record struct ExpensePeriodRange(
    DateTimeOffset StartUtcInclusive,
    DateTimeOffset EndUtcExclusive,
    DateOnly StartLocalDate,
    DateOnly EndLocalDateInclusive,
    string Label);

public static class ExpensePeriodRangeCalculator
{
    public static ExpensePeriodRange ForDaily(DateTime? localDay)
    {
        var day = DateOnly.FromDateTime((localDay ?? DateTime.Today).Date);
        return ForLocalRange(day, day, $"{day:dd MMM yyyy} (daily)");
    }

    public static ExpensePeriodRange ForWeekly(DateTime? anchorLocal)
    {
        var anchor = DateOnly.FromDateTime((anchorLocal ?? DateTime.Today).Date);
        var mondayOffset = (7 + (anchor.DayOfWeek - DayOfWeek.Monday)) % 7;
        var start = anchor.AddDays(-mondayOffset);
        var end = start.AddDays(6);
        return ForLocalRange(start, end, $"{start:dd MMM} – {end:dd MMM yyyy} (week)");
    }

    public static ExpensePeriodRange ForMonthly(DateTime? anchorLocal)
    {
        var anchor = DateOnly.FromDateTime((anchorLocal ?? DateTime.Today).Date);
        var start = new DateOnly(anchor.Year, anchor.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return ForLocalRange(start, end, $"{start:MMMM yyyy} (month)");
    }

    /// <summary>Local calendar midnight for the date shown in the expense date picker.</summary>
    public static DateTimeOffset ToLocalCalendarMidnight(DateTime localCalendarDate)
    {
        var date = localCalendarDate.Date;
        var offset = TimeZoneInfo.Local.GetUtcOffset(date);
        return new DateTimeOffset(date, offset);
    }

    public static DateOnly ToLocalExpenseDate(DateTimeOffset stored) =>
        DateOnly.FromDateTime(stored.ToLocalTime().Date);

    public static bool ContainsLocalDate(ExpensePeriodRange range, DateOnly expenseLocalDate) =>
        expenseLocalDate >= range.StartLocalDate && expenseLocalDate <= range.EndLocalDateInclusive;

    private static ExpensePeriodRange ForLocalRange(DateOnly start, DateOnly endInclusive, string label)
    {
        var startUtc = ToUtcStart(start);
        var endUtc = ToUtcStart(endInclusive.AddDays(1));
        return new ExpensePeriodRange(startUtc, endUtc, start, endInclusive, label);
    }

    private static DateTimeOffset ToUtcStart(DateOnly localDate)
    {
        var date = localDate.ToDateTime(TimeOnly.MinValue);
        var offset = TimeZoneInfo.Local.GetUtcOffset(date);
        return new DateTimeOffset(date, offset);
    }
}