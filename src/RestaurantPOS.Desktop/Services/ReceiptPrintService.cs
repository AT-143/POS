namespace RestaurantPOS.Desktop.Services;

public sealed record ReceiptPrintResult(bool Success, string Message, bool OpenedPreviewFallback);

public interface IReceiptPrintService
{
    /// <summary>
    /// Sends receipt/KOT to the thermal printer in one step (no preview). Opens preview only when thermal print fails.
    /// </summary>
    ReceiptPrintResult PrintReceipt(string jobTitle, string markedUpBody, int paperWidthMm, bool openPreviewOnFailure = true);
}

public sealed class ReceiptPrintService(
    IThermalReceiptPrintService thermalPrint,
    IDesktopLocalSettingsStore localSettings) : IReceiptPrintService
{
    public ReceiptPrintResult PrintReceipt(
        string jobTitle,
        string markedUpBody,
        int paperWidthMm,
        bool openPreviewOnFailure = true)
    {
        if (TryDirectThermalPrint(markedUpBody, paperWidthMm, out var printerName, out var thermalMessage))
        {
            return new ReceiptPrintResult(true, thermalMessage, false);
        }

        if (openPreviewOnFailure)
        {
            Views.PrintPreviewWindow.ShowModal(jobTitle, markedUpBody, paperWidthMm);
            return new ReceiptPrintResult(
                false,
                string.IsNullOrWhiteSpace(printerName)
                    ? "Could not print — check Receipt printer settings, then use Print in preview."
                    : $"Could not print to {printerName} — use Print in preview or fix the printer.",
                true);
        }

        return new ReceiptPrintResult(
            false,
            BuildFailureMessage(printerName),
            false);
    }

    internal bool TryDirectThermalPrint(
        string markedUpBody,
        int paperWidthMm,
        out string? printerName,
        out string message)
    {
        message = string.Empty;
        printerName = null;

        var settings = localSettings.Current;
        if (!settings.UseEscPosThermalPrint)
        {
            return false;
        }

        var installed = thermalPrint.ListInstalledPrinters();
        printerName = ThermalPrinterDiscovery.ResolveReceiptPrinterName(settings.ThermalPrinterName, installed);
        if (string.IsNullOrWhiteSpace(printerName))
        {
            return false;
        }

        var result = thermalPrint.TryPrintRaw(markedUpBody, paperWidthMm, printerName);
        if (!result.Success)
        {
            message = result.Message;
            return false;
        }

        message = result.Message;
        return true;
    }

    private static string BuildFailureMessage(string? printerName) =>
        string.IsNullOrWhiteSpace(printerName)
            ? "No thermal printer found. Open Management → Receipt printer and save your TVS name."
            : $"Thermal print to “{printerName}” failed. Check power/USB and Receipt printer settings.";
}