namespace RestaurantPOS.Desktop.Services;

/// <summary>Helpers for TVS and other ESC/POS thermal printers common on Indian counters.</summary>
public static class ThermalPrinterDiscovery
{
    public static bool LooksLikeTvsPrinter(string printerName) =>
        printerName.Contains("TVS", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("RP 3", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("LP 4", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("MLP", StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<string> OrderForPicker(IReadOnlyList<string> installedPrinters) =>
        installedPrinters
            .OrderByDescending(LooksLikeTvsPrinter)
            .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public static string? TryGuessTvsPrinter(IReadOnlyList<string> installedPrinters) =>
        installedPrinters.FirstOrDefault(LooksLikeTvsPrinter);
}