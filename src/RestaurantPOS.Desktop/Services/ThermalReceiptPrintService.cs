using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Printing.Discovery;
using RestaurantPOS.Printing.Rendering;
using RestaurantPOS.Printing.Transport;

namespace RestaurantPOS.Desktop.Services;

public interface IThermalReceiptPrintService
{
    IReadOnlyList<string> ListInstalledPrinters();

    ThermalPrintResult TryPrintRaw(string markedUpReceiptText, int paperWidthMm, string printerName);
}

public sealed record ThermalPrintResult(bool Success, string Message);

public sealed class ThermalReceiptPrintService : IThermalReceiptPrintService
{
    private readonly WindowsSpoolerPrinterTransport _transport = new();

    public IReadOnlyList<string> ListInstalledPrinters() => WindowsPrinterDiscovery.ListInstalledPrinters();

    public ThermalPrintResult TryPrintRaw(string markedUpReceiptText, int paperWidthMm, string printerName)
    {
        if (string.IsNullOrWhiteSpace(printerName))
        {
            return new ThermalPrintResult(false, "No thermal printer selected.");
        }

        try
        {
            var payload = ReceiptEscPosRenderer.Render(markedUpReceiptText, paperWidthMm);
            var endpoint = new PrinterEndpoint
            {
                Address = printerName.Trim(),
                ConnectionType = PrinterConnectionType.WindowsUsbSpooler,
            };

            var result = _transport.SendAsync(endpoint, payload).GetAwaiter().GetResult();
            return result.Success
                ? new ThermalPrintResult(true, result.StatusDetail ?? "Sent to thermal printer.")
                : new ThermalPrintResult(false, result.ErrorMessage ?? "Thermal print failed.");
        }
        catch (Exception ex)
        {
            return new ThermalPrintResult(false, ex.Message);
        }
    }
}