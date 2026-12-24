using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.Tests;

public sealed class IndianMoneyTests
{
    [Theory]
    [InlineData(126.49, 126, -0.49)]
    [InlineData(126.50, 127, 0.50)]
    [InlineData(100.00, 100, 0)]
    public void RoundBillToRupee_Rounds_To_Nearest_Rupee(decimal input, decimal payable, decimal roundOff)
    {
        var result = IndianMoney.RoundBillToRupee(input);
        Assert.Equal(payable, result.PayableTotal);
        Assert.Equal(roundOff, result.RoundOffAmount);
    }

    [Fact]
    public void Format_Uses_Rupee_Symbol()
    {
        IndianMoney.ApplyApplicationCulture();
        var text = IndianMoney.Format(42.5m);
        Assert.Contains("₹", text, StringComparison.Ordinal);
        Assert.DoesNotContain("$", text, StringComparison.Ordinal);
    }
}