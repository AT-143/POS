using System.Globalization;
using System.Windows.Data;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Desktop.Converters;

public sealed class AnalyticsDatePresetDisplayConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            AnalyticsDatePreset.Today => "Today",
            AnalyticsDatePreset.Yesterday => "Yesterday",
            AnalyticsDatePreset.Last7Days => "Last 7 days",
            AnalyticsDatePreset.Last10Days => "Last 10 days",
            AnalyticsDatePreset.Last15Days => "Last 15 days",
            AnalyticsDatePreset.Last30Days => "Last 30 days",
            AnalyticsDatePreset.CurrentWeek => "This week",
            AnalyticsDatePreset.PreviousWeek => "Previous week",
            AnalyticsDatePreset.CurrentMonth => "This month",
            AnalyticsDatePreset.PreviousMonth => "Previous month",
            AnalyticsDatePreset.CurrentYear => "This year",
            AnalyticsDatePreset.PreviousYear => "Previous year",
            AnalyticsDatePreset.Custom => "Custom range",
            _ => value?.ToString() ?? string.Empty,
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public sealed class AnalyticsComparisonDisplayConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            AnalyticsComparisonMode.None => "No comparison",
            AnalyticsComparisonMode.PreviousPeriod => "Previous period",
            AnalyticsComparisonMode.Last10VsPreceding10 => "Last 10 vs prior 10 days",
            AnalyticsComparisonMode.ThisMonthVsPreviousMonth => "This month vs last month",
            AnalyticsComparisonMode.ThisYearVsPreviousYear => "This year vs last year",
            _ => value?.ToString() ?? string.Empty,
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public sealed class ReportExportFormatDisplayConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            ReportExportFormat.Csv => "CSV",
            ReportExportFormat.Excel => "Excel",
            ReportExportFormat.Pdf => "PDF",
            _ => value?.ToString() ?? string.Empty,
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
