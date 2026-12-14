using System.Globalization;
using RestaurantPOS.Analytics.Metrics;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.Analytics.Reporting;

public static class AnalyticsReportComposer
{
    public static ProductAnalyticsDto ComposeProducts(IReadOnlyList<LineFact> lines)
    {
        var byProduct = lines
            .GroupBy(line => line.ProductId)
            .Select(group =>
            {
                var first = group.First();
                return new ProductRankDto(
                    group.Key,
                    first.ProductName,
                    first.CategoryName,
                    group.Sum(line => line.Quantity),
                    group.Sum(line => line.Revenue));
            })
            .ToList();

        var topQty = byProduct.OrderByDescending(row => row.Quantity).Take(10).ToList();
        var topRev = byProduct.OrderByDescending(row => row.Revenue).Take(10).ToList();
        var bottom = byProduct.Where(row => row.Revenue > 0).OrderBy(row => row.Revenue).Take(10).ToList();
        var least = byProduct.Where(row => row.Quantity > 0).OrderBy(row => row.Quantity).Take(10).ToList();

        var categories = lines
            .GroupBy(line => line.CategoryName)
            .Select(group => new CategoryPerformanceDto(group.Key, group.Sum(line => line.Quantity), group.Sum(line => line.Revenue)))
            .OrderByDescending(row => row.Revenue)
            .ToList();

        var variants = lines
            .Where(line => line.VariantId is not null)
            .GroupBy(line => line.VariantId)
            .Select(group =>
            {
                var first = group.First();
                return new VariantPerformanceDto(group.Key, first.VariantName, group.Sum(line => line.Quantity), group.Sum(line => line.Revenue));
            })
            .OrderByDescending(row => row.Revenue)
            .ToList();

        return new ProductAnalyticsDto(topQty, topRev, bottom, least, categories, variants);
    }

    public static TimeAnalyticsDto ComposeTime(
        IReadOnlyList<BillFact> bills,
        TimeZoneInfo zone)
    {
        var localBills = bills
            .Where(bill => bill.CountsTowardSales)
            .Select(bill =>
            {
                var local = TimeZoneInfo.ConvertTime(bill.FinalizedAtUtc, zone);
                return (Local: local, bill.Subtotal - bill.DiscountTotal - bill.RefundTotal, bill);
            })
            .ToList();

        TimeBucketDto[] Bucket(IEnumerable<(DateTimeOffset Local, decimal Net, BillFact Bill)> source, Func<DateTimeOffset, string> label) =>
            source.GroupBy(item => label(item.Local))
                .Select(group => new TimeBucketDto(
                    group.Key,
                    group.Sum(item => item.Bill.Subtotal),
                    group.Sum(item => item.Net),
                    group.Count()))
                .OrderBy(bucket => bucket.Label)
                .ToArray();

        var hourly = Bucket(localBills, local => local.ToString("HH:00"));
        var daily = Bucket(localBills, local => local.ToString("yyyy-MM-dd"));
        var weekly = Bucket(localBills, local => $"{local.Year}-W{ISOWeek.GetWeekOfYear(local.DateTime):00}");
        var monthly = Bucket(localBills, local => local.ToString("yyyy-MM"));
        var yearly = Bucket(localBills, local => local.ToString("yyyy"));

        var peak = hourly.OrderByDescending(bucket => bucket.NetSales).Take(5).ToList();
        var weekday = Bucket(localBills, local => local.DayOfWeek.ToString());

        return new TimeAnalyticsDto(hourly, daily, weekly, monthly, yearly, peak, weekday);
    }

    public static IReadOnlyList<ChartSeriesDto> ComposeCharts(
        DashboardMetricsDto dashboard,
        ProductAnalyticsDto products,
        TimeAnalyticsDto time)
    {
        var charts = new List<ChartSeriesDto>
        {
            new(
                "payment-mix",
                "Payment methods",
                ChartKind.Pie,
                [
                    new("Cash", dashboard.PaymentTotals.Cash),
                    new("UPI", dashboard.PaymentTotals.Upi),
                    new("Card", dashboard.PaymentTotals.Card),
                    new("Other", dashboard.PaymentTotals.Other),
                ]),
            new(
                "daily-net-sales",
                "Daily net sales",
                ChartKind.Line,
                time.Daily.Select(bucket => new ChartPointDto(bucket.Label, bucket.NetSales)).ToList()),
            new(
                "hourly-orders",
                "Hourly orders",
                ChartKind.Area,
                time.Hourly.Select(bucket => new ChartPointDto(bucket.Label, bucket.Orders)).ToList()),
            new(
                "top-products-revenue",
                "Top products by revenue",
                ChartKind.Bar,
                products.TopByRevenue.Select(row => new ChartPointDto(row.ProductName, row.Revenue)).ToList()),
            new(
                "category-revenue",
                "Category performance",
                ChartKind.Bar,
                products.CategoryPerformance.Select(row => new ChartPointDto(row.CategoryName, row.Revenue)).ToList()),
        };

        return charts;
    }
}