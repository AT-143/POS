namespace RestaurantPOS.Contracts.Analytics;

public enum AnalyticsDatePreset
{
    Today,
    Yesterday,
    Last7Days,
    Last10Days,
    Last15Days,
    Last30Days,
    CurrentWeek,
    PreviousWeek,
    CurrentMonth,
    PreviousMonth,
    CurrentYear,
    PreviousYear,
    Custom,
}

public enum AnalyticsComparisonMode
{
    None,
    PreviousPeriod,
    Last10VsPreceding10,
    ThisMonthVsPreviousMonth,
    ThisYearVsPreviousYear,
}

public enum ChartKind
{
    Line,
    Bar,
    Pie,
    Area,
}

public enum ReportExportFormat
{
    Csv,
    Excel,
    Pdf,
}

public sealed record AnalyticsQueryRequest(
    AnalyticsDatePreset Preset = AnalyticsDatePreset.Today,
    DateOnly? CustomFromLocal = null,
    DateOnly? CustomToLocal = null,
    AnalyticsComparisonMode Comparison = AnalyticsComparisonMode.None,
    string? TimeZoneId = null);

public sealed record UtcDateRangeDto(
    DateTimeOffset StartUtcInclusive,
    DateTimeOffset EndUtcExclusive,
    string TimeZoneId,
    DateOnly LocalStart,
    DateOnly LocalEnd);

public sealed record DashboardMetricsDto(
    decimal GrossSales,
    decimal NetSales,
    int TotalOrders,
    decimal AverageOrderValue,
    decimal ItemsSold,
    decimal Discounts,
    decimal Refunds,
    int CancelledOrders,
    decimal TaxCollected,
    PaymentMethodTotalsDto PaymentTotals,
    MetricDefinitionsDto Definitions);

public sealed record MetricDefinitionsDto(
    string GrossSales,
    string NetSales,
    string TaxCollected,
    string Collections,
    string EstimatedProfit);

public sealed record PaymentMethodTotalsDto(
    decimal Cash,
    decimal Upi,
    decimal Card,
    decimal Other,
    decimal TotalCollections);

public sealed record ProductRankDto(
    Guid ProductId,
    string ProductName,
    string? CategoryName,
    decimal Quantity,
    decimal Revenue);

public sealed record ProductAnalyticsDto(
    IReadOnlyList<ProductRankDto> TopByQuantity,
    IReadOnlyList<ProductRankDto> TopByRevenue,
    IReadOnlyList<ProductRankDto> BottomByRevenue,
    IReadOnlyList<ProductRankDto> LeastOrdered,
    IReadOnlyList<CategoryPerformanceDto> CategoryPerformance,
    IReadOnlyList<VariantPerformanceDto> VariantPerformance);

public sealed record CategoryPerformanceDto(string CategoryName, decimal Quantity, decimal Revenue);

public sealed record VariantPerformanceDto(Guid? VariantId, string VariantName, decimal Quantity, decimal Revenue);

public sealed record TimeBucketDto(string Label, decimal GrossSales, decimal NetSales, int Orders);

public sealed record TimeAnalyticsDto(
    IReadOnlyList<TimeBucketDto> Hourly,
    IReadOnlyList<TimeBucketDto> Daily,
    IReadOnlyList<TimeBucketDto> Weekly,
    IReadOnlyList<TimeBucketDto> Monthly,
    IReadOnlyList<TimeBucketDto> Yearly,
    IReadOnlyList<TimeBucketDto> PeakHours,
    IReadOnlyList<TimeBucketDto> WeekdayComparison);

public sealed record FinancialAnalyticsDto(
    decimal CashCollections,
    decimal UpiCollections,
    decimal CardCollections,
    decimal Discounts,
    decimal Refunds,
    decimal TaxCollections,
    decimal NetSales,
    decimal GrossCollections);

public sealed record OrderTypeSplitDto(string OrderType, int Orders, decimal NetSales);

public sealed record CashierPerformanceDto(Guid? CashierUserId, int Orders, decimal NetSales);

public sealed record BranchComparisonDto(Guid BranchId, string BranchName, decimal NetSales, int Orders);

public sealed record BusinessAnalyticsDto(
    IReadOnlyList<OrderTypeSplitDto> OrderTypeSplit,
    IReadOnlyList<CashierPerformanceDto> CashierPerformance,
    IReadOnlyList<BranchComparisonDto> BranchComparisons,
    decimal InventoryConsumption,
    decimal Expenses,
    decimal EstimatedProfit,
    decimal EstimatedMarginPercent);

public sealed record ChartPointDto(string Label, decimal Value, decimal? SecondaryValue = null);

public sealed record ChartSeriesDto(string Key, string Title, ChartKind Kind, IReadOnlyList<ChartPointDto> Points);

public sealed record PeriodComparisonDto(
    UtcDateRangeDto CurrentRange,
    UtcDateRangeDto? ComparisonRange,
    DashboardMetricsDto Current,
    DashboardMetricsDto? Comparison,
    decimal? GrossSalesChangePercent,
    decimal? NetSalesChangePercent,
    decimal? OrdersChangePercent);

public sealed record AnalyticsReportDto(
    UtcDateRangeDto Range,
    DashboardMetricsDto Dashboard,
    ProductAnalyticsDto Products,
    TimeAnalyticsDto Time,
    FinancialAnalyticsDto Financial,
    BusinessAnalyticsDto Business,
    IReadOnlyList<ChartSeriesDto> Charts,
    PeriodComparisonDto? Comparison);

public sealed record AnalyticsExportRequest(
    AnalyticsQueryRequest Query,
    ReportExportFormat Format,
    string? ReportTitle = null);

public sealed record AnalyticsExportResult(
    string FileName,
    string ContentType,
    byte[] Content);