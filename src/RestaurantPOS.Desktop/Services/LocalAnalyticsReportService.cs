using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Analytics.DateRanges;
using RestaurantPOS.Analytics.Metrics;
using RestaurantPOS.Analytics.Reporting;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Desktop.Models;
using RestaurantPOS.Desktop.Persistence;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Services;

public interface ILocalAnalyticsReportService
{
    Task<AnalyticsReportDto> GetReportAsync(AnalyticsQueryRequest request, CancellationToken cancellationToken = default);
}

public sealed class LocalAnalyticsReportService(IDbContextFactory<LocalPosDbContext> dbFactory) : ILocalAnalyticsReportService
{
    private const string DefaultTimeZoneId = "Asia/Kolkata";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<AnalyticsReportDto> GetReportAsync(
        AnalyticsQueryRequest request,
        CancellationToken cancellationToken = default)
    {
        var timeZoneId = request.TimeZoneId ?? DefaultTimeZoneId;
        var now = DateTimeOffset.UtcNow;
        var range = AnalyticsDateRangeResolver.Resolve(
            request.Preset,
            now,
            timeZoneId,
            DayOfWeek.Monday,
            request.CustomFromLocal,
            request.CustomToLocal);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var rows = await db.CompletedBills.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        rows = rows
            .Where(row => row.CompletedAtUtc >= range.StartUtcInclusive && row.CompletedAtUtc < range.EndUtcExclusive)
            .ToList();

        var billFacts = new List<BillFact>();
        var payments = new List<PaymentFact>();
        var lines = new List<LineFact>();

        foreach (var row in rows)
        {
            var parsed = LocalBillAnalyticsParser.Parse(row);
            billFacts.Add(parsed.Bill);
            payments.Add(parsed.Payment);
            lines.AddRange(parsed.Lines);
        }

        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var dashboard = SalesMetricsCalculator.ComputeDashboard(billFacts, payments, cancelledOrders: 0);
        var products = AnalyticsReportComposer.ComposeProducts(lines);
        var time = AnalyticsReportComposer.ComposeTime(billFacts, zone);

        var financial = new FinancialAnalyticsDto(
            dashboard.PaymentTotals.Cash,
            dashboard.PaymentTotals.Upi,
            dashboard.PaymentTotals.Card,
            dashboard.Discounts,
            dashboard.Refunds,
            dashboard.TaxCollected,
            dashboard.NetSales,
            dashboard.PaymentTotals.TotalCollections);

        var expenseRows = await db.Expenses.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        var expenses = expenseRows
            .Where(expense => expense.ExpenseDateUtc >= range.StartUtcInclusive && expense.ExpenseDateUtc < range.EndUtcExclusive)
            .Sum(expense => expense.Amount);

        var consumption = lines.Sum(line => line.Quantity * line.UnitCost);
        var estimatedProfit = dashboard.NetSales - consumption - expenses;
        var margin = dashboard.NetSales == 0 ? 0 : Math.Round(estimatedProfit / dashboard.NetSales * 100m, 2);

        var orderSplit = billFacts
            .Where(bill => bill.CountsTowardSales && bill.OrderType is not null)
            .GroupBy(bill => bill.OrderType!)
            .Select(group => new OrderTypeSplitDto(group.Key, group.Count(), group.Sum(b => b.Subtotal - b.DiscountTotal - b.RefundTotal)))
            .ToList();

        var business = new BusinessAnalyticsDto(
            orderSplit,
            [],
            [],
            consumption,
            expenses,
            estimatedProfit,
            margin);

        var charts = AnalyticsReportComposer.ComposeCharts(dashboard, products, time);

        PeriodComparisonDto? comparison = null;
        if (request.Comparison != AnalyticsComparisonMode.None)
        {
            var compareRange = AnalyticsDateRangeResolver.ResolveComparisonRange(
                request.Comparison,
                range,
                now,
                timeZoneId,
                DayOfWeek.Monday);

            if (compareRange.StartUtcInclusive != range.StartUtcInclusive)
            {
                var compareRows = await db.CompletedBills.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
                compareRows = compareRows
                    .Where(row => row.CompletedAtUtc >= compareRange.StartUtcInclusive
                        && row.CompletedAtUtc < compareRange.EndUtcExclusive)
                    .ToList();

                var compareBills = new List<BillFact>();
                var comparePayments = new List<PaymentFact>();
                foreach (var row in compareRows)
                {
                    var parsed = LocalBillAnalyticsParser.Parse(row);
                    compareBills.Add(parsed.Bill);
                    comparePayments.Add(parsed.Payment);
                }

                var compareDashboard = SalesMetricsCalculator.ComputeDashboard(compareBills, comparePayments, 0);
                comparison = new PeriodComparisonDto(
                    range,
                    compareRange,
                    dashboard,
                    compareDashboard,
                    SalesMetricsCalculator.PercentChange(dashboard.GrossSales, compareDashboard.GrossSales),
                    SalesMetricsCalculator.PercentChange(dashboard.NetSales, compareDashboard.NetSales),
                    SalesMetricsCalculator.PercentChange(dashboard.TotalOrders, compareDashboard.TotalOrders));
            }
        }

        return new AnalyticsReportDto(range, dashboard, products, time, financial, business, charts, comparison);
    }
}

internal static class LocalBillAnalyticsParser
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    internal static (BillFact Bill, PaymentFact Payment, IReadOnlyList<LineFact> Lines) Parse(CompletedBillRecord row)
    {
        decimal subtotal;
        decimal discount;
        decimal tax;
        decimal itemsSold;
        string? orderType = null;
        var lineFacts = new List<LineFact>();

        if (!string.IsNullOrWhiteSpace(row.TaxSnapshotJson))
        {
            var snapshot = GstTaxSnapshotSerializer.Deserialize(row.TaxSnapshotJson);
            if (snapshot is not null)
            {
                subtotal = snapshot.SubtotalBeforeDiscount;
                discount = snapshot.DiscountTotal;
                tax = snapshot.TaxTotal;
                itemsSold = snapshot.Lines.Sum(line => line.Quantity);
                foreach (var line in snapshot.Lines)
                {
                    lineFacts.Add(new LineFact
                    {
                        ProductId = line.ProductId,
                        ProductName = line.ProductName,
                        CategoryName = string.Empty,
                        Quantity = line.Quantity,
                        Revenue = line.TaxableValue,
                        UnitCost = 0,
                    });
                }
            }
            else
            {
                (subtotal, discount, tax, itemsSold) = FallbackTotals(row);
            }
        }
        else if (!string.IsNullOrWhiteSpace(row.ReplayJson))
        {
            DemoBillReplayData? replay = null;
            try
            {
                replay = JsonSerializer.Deserialize<DemoBillReplayData>(row.ReplayJson, JsonOptions);
            }
            catch
            {
                // ignored
            }

            if (replay is not null && replay.Lines.Count > 0)
            {
                subtotal = replay.Lines.Sum(line => line.LineTotal);
                discount = replay.DiscountAmount;
                itemsSold = replay.Lines.Sum(line => line.Quantity);
                orderType = replay.OrderType;
                tax = Math.Max(0m, row.GrandTotal - subtotal + discount);
                foreach (var line in replay.Lines)
                {
                    lineFacts.Add(new LineFact
                    {
                        ProductId = line.ProductId,
                        ProductName = line.ProductName,
                        CategoryName = string.Empty,
                        Quantity = line.Quantity,
                        Revenue = line.LineTotal,
                        UnitCost = 0,
                    });
                }
            }
            else
            {
                (subtotal, discount, tax, itemsSold) = FallbackTotals(row);
            }
        }
        else
        {
            (subtotal, discount, tax, itemsSold) = FallbackTotals(row);
        }

        var bill = new BillFact
        {
            BillId = row.Id,
            Subtotal = subtotal,
            DiscountTotal = discount,
            TaxTotal = tax,
            RefundTotal = 0,
            RefundedTax = 0,
            ItemsSold = itemsSold,
            CountsTowardSales = true,
            FinalizedAtUtc = row.CompletedAtUtc,
            OrderType = orderType,
        };

        var payment = new PaymentFact
        {
            EntryType = PaymentFactEntryType.Sale,
            Method = row.PaymentMethod,
            Amount = row.GrandTotal,
            RecordedAtUtc = row.CompletedAtUtc,
        };

        return (bill, payment, lineFacts);
    }

    private static (decimal Subtotal, decimal Discount, decimal Tax, decimal ItemsSold) FallbackTotals(CompletedBillRecord row)
    {
        var subtotal = row.GrandTotal;
        return (subtotal, 0m, 0m, 0m);
    }
}