using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public static class BillNumberFormatter
{
    public static (string BillNumber, string TokenNumber) PeekNext(
        IDesktopLocalSettingsStore settings,
        DesktopOptions options)
    {
        var sequence = settings.PeekNextDailyTicketNumber();
        var bill = $"{options.BillNumberPrefix}{DateTime.Now:yyMMdd}-{sequence:D4}";
        var token = $"{options.TokenNumberPrefix}{sequence:D3}";
        return (bill, token);
    }
}