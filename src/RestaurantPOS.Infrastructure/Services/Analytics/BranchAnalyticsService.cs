using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Analytics.DateRanges;
using RestaurantPOS.Analytics.Metrics;
using RestaurantPOS.Analytics.Reporting;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Services.Analytics;

public sealed class BranchAnalyticsService(
    BranchDbContext dbContext,
    ITenantContext tenantContext) : IAnalyticsService
{
    public async Task<AnalyticsReportDto> GetReportAsync(AnalyticsQueryRequest request, CancellationToken cancellationToken = default)
    {
        if (tenantContext.BranchId is null || tenantContext.OrganizationId is null)
        {
            throw new InvalidOperationException("Branch context is required for analytics.");
        }

        var branchId = tenantContext.BranchId.Value;
        var settings = await dbContext.BranchReportingSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(entry => entry.BranchId == branchId, cancellationToken)
            .ConfigureAwait(false);

        var timeZoneId = request.TimeZoneId ?? settings?.TimeZoneId ?? "Asia/Kolkata";
        var weekStartsOn = settings?.WeekStartsOn ?? DayOfWeek.Monday;
        var now = DateTimeOffset.UtcNow;

        var range = AnalyticsDateRangeResolver.Resolve(
            request.Preset,
            now,
            timeZoneId,
            weekStartsOn,
            request.CustomFromLocal,
            request.CustomToLocal);

        var facts = await LoadFactsAsync(branchId, range.StartUtcInclusive, range.EndUtcExclusive, cancellationToken)
            .ConfigureAwait(false);

        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var dashboard = SalesMetricsCalculator.ComputeDashboard(
            facts.Bills,
            facts.Payments,
            facts.CancelledOrders);

        var products = AnalyticsReportComposer.ComposeProducts(facts.Lines);
        var time = AnalyticsReportComposer.ComposeTime(facts.Bills, zone);

        var financial = new FinancialAnalyticsDto(
            dashboard.PaymentTotals.Cash,
            dashboard.PaymentTotals.Upi,
            dashboard.PaymentTotals.Card,
            dashboard.Discounts,
            dashboard.Refunds,
            dashboard.TaxCollected,
            dashboard.NetSales,
            dashboard.PaymentTotals.TotalCollections);

        var consumption = facts.Lines.Sum(line => line.Quantity * line.UnitCost);
        var expenses = facts.ExpenseTotal;
        var estimatedProfit = dashboard.NetSales - consumption - expenses;
        var margin = dashboard.NetSales == 0 ? 0 : Math.Round(estimatedProfit / dashboard.NetSales * 100m, 2);

        var orderSplit = facts.Bills
            .Where(bill => bill.CountsTowardSales)
            .GroupBy(bill => bill.OrderType ?? "Unknown")
            .Select(group => new OrderTypeSplitDto(group.Key, group.Count(), group.Sum(b => b.Subtotal - b.DiscountTotal - b.RefundTotal)))
            .ToList();

        var cashier = facts.Bills
            .Where(bill => bill.CountsTowardSales)
            .GroupBy(bill => bill.CashierUserId)
            .Select(group => new CashierPerformanceDto(group.Key, group.Count(), group.Sum(b => b.Subtotal - b.DiscountTotal - b.RefundTotal)))
            .OrderByDescending(row => row.NetSales)
            .ToList();

        var business = new BusinessAnalyticsDto(
            orderSplit,
            cashier,
            [
                new BranchComparisonDto(branchId, "Current branch", dashboard.NetSales, dashboard.TotalOrders),
            ],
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
                weekStartsOn);

            if (compareRange.StartUtcInclusive != range.StartUtcInclusive)
            {
                var compareFacts = await LoadFactsAsync(
                        branchId,
                        compareRange.StartUtcInclusive,
                        compareRange.EndUtcExclusive,
                        cancellationToken)
                    .ConfigureAwait(false);

                var compareDashboard = SalesMetricsCalculator.ComputeDashboard(
                    compareFacts.Bills,
                    compareFacts.Payments,
                    compareFacts.CancelledOrders);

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

    private async Task<AnalyticsFacts> LoadFactsAsync(
        Guid branchId,
        DateTimeOffset startUtc,
        DateTimeOffset endUtc,
        CancellationToken cancellationToken)
    {
        var billRows = await dbContext.Bills
            .AsNoTracking()
            .Where(bill => bill.BranchId == branchId && bill.IsFinalized)
            .Select(bill => new
            {
                bill.Id,
                bill.Subtotal,
                bill.DiscountTotal,
                bill.TaxTotal,
                bill.RefundTotal,
                bill.Status,
                bill.FinalizedAtUtc,
                bill.CashierUserId,
                bill.OrderId,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var bills = billRows
            .Where(bill =>
            {
                var at = bill.FinalizedAtUtc ?? DateTimeOffset.MinValue;
                return at >= startUtc && at < endUtc;
            })
            .ToList();

        var billIds = bills.Select(bill => bill.Id).ToList();

        var itemsSold = billIds.Count == 0
            ? new Dictionary<Guid, decimal>()
            : await dbContext.BillItems
                .AsNoTracking()
                .Where(item => billIds.Contains(item.BillId))
                .GroupBy(item => item.BillId)
                .Select(group => new { BillId = group.Key, Qty = group.Sum(item => item.Quantity) })
                .ToDictionaryAsync(row => row.BillId, row => row.Qty, cancellationToken)
                .ConfigureAwait(false);

        var cancelledOrderTimes = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.BranchId == branchId && order.Status == OrderStatus.Cancelled)
            .Select(order => order.UpdatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var orders = cancelledOrderTimes.Count(at => at >= startUtc && at < endUtc);

        var orderIds = bills.Where(bill => bill.OrderId.HasValue).Select(bill => bill.OrderId!.Value).Distinct().ToList();
        var orderTypes = orderIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await dbContext.Orders
                .AsNoTracking()
                .Where(order => orderIds.Contains(order.Id))
                .Select(order => new { order.Id, order.OrderType })
                .ToDictionaryAsync(order => order.Id, order => order.OrderType.ToString(), cancellationToken)
                .ConfigureAwait(false);

        var billFacts = bills.Select(bill =>
        {
            var counts = bill.Status is BillStatus.Voided ? false : true;
            return new BillFact
            {
                BillId = bill.Id,
                Subtotal = bill.Subtotal,
                DiscountTotal = bill.DiscountTotal,
                TaxTotal = bill.TaxTotal,
                RefundTotal = bill.RefundTotal,
                RefundedTax = bill.Status == BillStatus.Refunded ? bill.TaxTotal : 0,
                ItemsSold = itemsSold.GetValueOrDefault(bill.Id),
                CountsTowardSales = counts && bill.Status != BillStatus.Voided,
                FinalizedAtUtc = bill.FinalizedAtUtc ?? DateTimeOffset.UtcNow,
                CashierUserId = bill.CashierUserId,
                OrderType = bill.OrderId is Guid orderId && orderTypes.TryGetValue(orderId, out var type) ? type : "Takeaway",
            };
        }).ToList();

        var payments = (await dbContext.Payments
            .AsNoTracking()
            .Where(payment => payment.BranchId == branchId)
            .Select(payment => new
            {
                payment.EntryType,
                payment.Method,
                payment.Amount,
                RecordedAt = payment.RecordedAtUtc ?? payment.CreatedAtUtc,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false))
            .Where(payment => payment.RecordedAt >= startUtc && payment.RecordedAt < endUtc)
            .Select(payment => new PaymentFact
            {
                EntryType = payment.EntryType == PaymentEntryType.Refund
                    ? PaymentFactEntryType.Refund
                    : PaymentFactEntryType.Sale,
                Method = payment.Method.ToString(),
                Amount = payment.Amount,
                RecordedAtUtc = payment.RecordedAt,
            })
            .ToList();

        var lines = billIds.Count == 0
            ? []
            : await (
                from item in dbContext.BillItems.AsNoTracking()
                join product in dbContext.Products.AsNoTracking() on item.ProductId equals product.Id
                join category in dbContext.Categories.AsNoTracking() on product.CategoryId equals category.Id
                where billIds.Contains(item.BillId)
                select new LineFact
                {
                    ProductId = item.ProductId,
                    ProductName = item.Description,
                    CategoryName = category.Name,
                    VariantId = item.ProductVariantId,
                    VariantName = item.ProductVariantId.HasValue ? "Variant" : string.Empty,
                    Quantity = item.Quantity,
                    Revenue = item.LineTotal,
                    UnitCost = product.UnitCost,
                }).ToListAsync(cancellationToken).ConfigureAwait(false);

        var expenseTotal = (await dbContext.Expenses
            .AsNoTracking()
            .Where(expense => expense.BranchId == branchId)
            .Select(expense => new { expense.Amount, expense.ExpenseDateUtc })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false))
            .Where(expense => expense.ExpenseDateUtc >= startUtc && expense.ExpenseDateUtc < endUtc)
            .Sum(expense => expense.Amount);

        return new AnalyticsFacts(billFacts, payments, lines, orders, expenseTotal);
    }

    private sealed record AnalyticsFacts(
        IReadOnlyList<BillFact> Bills,
        IReadOnlyList<PaymentFact> Payments,
        IReadOnlyList<LineFact> Lines,
        int CancelledOrders,
        decimal ExpenseTotal);
}