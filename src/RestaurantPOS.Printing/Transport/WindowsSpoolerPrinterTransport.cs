using System.Runtime.Versioning;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Printing.Discovery;
using RestaurantPOS.Printing.EscPos;

namespace RestaurantPOS.Printing.Transport;

/// <summary>Windows USB / LAN shared printers via spooler raw byte stream.</summary>
public sealed class WindowsSpoolerPrinterTransport : IPrinterTransport
{
    public bool CanHandle(PrinterEndpoint endpoint) =>
        OperatingSystem.IsWindows()
        && endpoint.ConnectionType is PrinterConnectionType.WindowsUsbSpooler or PrinterConnectionType.WindowsLanSpooler;

    public Task<PrintSendResult> SendAsync(PrinterEndpoint endpoint, byte[] payload, CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows())
        {
            return Task.FromResult(new PrintSendResult(false, "Windows spooler is only available on Windows."));
        }

        return Task.Run(() => SendWindows(endpoint, payload), cancellationToken);
    }

    public Task<PrintSendResult> ProbeAsync(PrinterEndpoint endpoint, CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows())
        {
            return Task.FromResult(new PrintSendResult(false, "Windows spooler is only available on Windows."));
        }

        var installed = WindowsPrinterDiscovery.ListInstalledPrinters();
        var found = installed.Any(name => string.Equals(name, endpoint.Address, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(found
            ? new PrintSendResult(true, StatusDetail: "Printer installed")
            : new PrintSendResult(false, $"Printer '{endpoint.Address}' not found."));
    }

    [SupportedOSPlatform("windows")]
    private static PrintSendResult SendWindows(PrinterEndpoint endpoint, byte[] payload)
    {
        try
        {
            var data = new List<byte>(payload);
            if (endpoint.OpenCashDrawerAfterPrint && endpoint.SupportsCashDrawer)
            {
                data.AddRange(EscPosCommands.OpenCashDrawer);
            }

            RawPrinterHelper.SendBytesToPrinter(endpoint.Address, data.ToArray());
            return new PrintSendResult(true, StatusDetail: "Spooler raw job submitted");
        }
        catch (Exception ex)
        {
            return new PrintSendResult(false, ex.Message);
        }
    }
}