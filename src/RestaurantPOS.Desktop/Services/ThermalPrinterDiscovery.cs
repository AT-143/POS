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

    public static bool IsGenericOfficePrinter(string printerName) =>
        printerName.Contains("PDF", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("OneNote", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("XPS", StringComparison.OrdinalIgnoreCase)
        || printerName.Contains("Fax", StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<string> PhysicalPrinters(IReadOnlyList<string> installedPrinters) =>
        installedPrinters
            .Where(name => !string.IsNullOrWhiteSpace(name) && !IsGenericOfficePrinter(name))
            .ToList();

    /// <summary>Saved name if still installed; else the only physical printer; else TVS guess.</summary>
    public static string? ResolveReceiptPrinterName(string? savedPrinterName, IReadOnlyList<string> installedPrinters)
    {
        var physical = PhysicalPrinters(installedPrinters);
        var saved = savedPrinterName?.Trim();
        if (!string.IsNullOrWhiteSpace(saved)
            && physical.Any(name => string.Equals(name, saved, StringComparison.OrdinalIgnoreCase)))
        {
            return physical.First(name => string.Equals(name, saved, StringComparison.OrdinalIgnoreCase));
        }

        if (physical.Count == 1)
        {
            return physical[0];
        }

        return TryGuessTvsPrinter(physical);
    }
}