namespace RestaurantPOS.Desktop.Configuration;

/// <summary>Counter-specific settings saved on this PC (thermal printer, paper width).</summary>
public sealed class DesktopLocalSettings
{
    public string? ThermalPrinterName { get; set; }

    public int BillPaperWidthMm { get; set; } = 80;

    public bool UseEscPosThermalPrint { get; set; } = true;

    /// <summary>Local calendar date (yyyy-MM-dd) for the current <see cref="DailyTicketNext"/> sequence.</summary>
    public string DailyTicketDate { get; set; } = string.Empty;

    /// <summary>Next token/bill sequence number to assign (1-based). Resets when <see cref="DailyTicketDate"/> changes.</summary>
    public int DailyTicketNext { get; set; } = 1;
}