using System.Runtime.Versioning;

namespace RestaurantPOS.Printing.Discovery;

public static class WindowsPrinterDiscovery
{
    public static IReadOnlyList<string> ListInstalledPrinters()
    {
        if (!OperatingSystem.IsWindows())
        {
            return [];
        }

        return ListWindowsPrinters();
    }

    [SupportedOSPlatform("windows")]
    private static IReadOnlyList<string> ListWindowsPrinters()
    {
        var printers = new List<string>();
        foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
        {
            printers.Add(printer);
        }

        return printers;
    }
}