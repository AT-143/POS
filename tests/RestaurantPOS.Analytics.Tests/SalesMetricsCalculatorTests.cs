using RestaurantPOS.Analytics.Metrics;
using Xunit;

namespace RestaurantPOS.Analytics.Tests;

public sealed class SalesMetricsCalculatorTests
{
    [Fact]
    public void Net_sales_subtracts_discounts_and_refunds_excludes_tax()
    {
        var bills = new List<BillFact>
        {
            new()
            {
                Subtotal = 1000m,
                DiscountTotal = 100m,
                TaxTotal = 50m,
                RefundTotal = 50m,
                CountsTowardSales = true,
                ItemsSold = 10,
            },
        };

        var dashboard = SalesMetricsCalculator.ComputeDashboard(bills, [], 0);
        Assert.Equal(1000m, dashboard.GrossSales);
        Assert.Equal(850m, dashboard.NetSales);
        Assert.Equal(100m, dashboard.Discounts);
        Assert.Equal(50m, dashboard.Refunds);
        Assert.Equal(50m, dashboard.TaxCollected);
    }

    [Fact]
    public void Voided_bills_excluded_from_gross()
    {
        var bills = new List<BillFact>
        {
            new() { Subtotal = 500m, CountsTowardSales = false },
            new() { Subtotal = 200m, CountsTowardSales = true, ItemsSold = 1 },
        };

        var dashboard = SalesMetricsCalculator.ComputeDashboard(bills, [], 0);
        Assert.Equal(200m, dashboard.GrossSales);
        Assert.Equal(1, dashboard.TotalOrders);
    }

    [Fact]
    public void Collections_net_refunds_by_payment_method()
    {
        var payments = new List<PaymentFact>
        {
            new() { EntryType = PaymentFactEntryType.Sale, Method = "Cash", Amount = 500m },
            new() { EntryType = PaymentFactEntryType.Refund, Method = "Cash", Amount = 100m },
            new() { EntryType = PaymentFactEntryType.Sale, Method = "UPI", Amount = 300m },
        };

        var totals = SalesMetricsCalculator.ComputePaymentTotals(payments);
        Assert.Equal(400m, totals.Cash);
        Assert.Equal(300m, totals.Upi);
        Assert.Equal(700m, totals.TotalCollections);
    }

    [Fact]
    public void Percent_change_handles_zero_previous()
    {
        Assert.Null(SalesMetricsCalculator.PercentChange(100m, 0m));
        Assert.Equal(50m, SalesMetricsCalculator.PercentChange(150m, 100m));
    }
}