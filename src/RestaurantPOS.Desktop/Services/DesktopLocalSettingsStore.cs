using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public interface IDesktopLocalSettingsStore
{
    DesktopLocalSettings Current { get; }

    event Action? SettingsChanged;

    void Save(DesktopLocalSettings settings);

    /// <summary>Reserves the next token number for today (local time). Sequence restarts at 1 each calendar day.</summary>
    int ReserveNextDailyTicketNumber();

    /// <summary>Next sequence value for today without consuming it (for ribbon display).</summary>
    int PeekNextDailyTicketNumber();
}

public sealed class DesktopLocalSettingsStore : IDesktopLocalSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _path;

    public DesktopLocalSettingsStore(IOptions<DesktopOptions> desktopOptions, IUiThemeService uiTheme)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestaurantPOS");
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "desktop-local-settings.json");

        var defaults = desktopOptions.Value;
        Current = Load(defaults, uiTheme.Preferences.ThermalPrinterName);
    }

    public DesktopLocalSettings Current { get; private set; }

    public event Action? SettingsChanged;

    public void Save(DesktopLocalSettings settings)
    {
        Current = new DesktopLocalSettings
        {
            ThermalPrinterName = settings.ThermalPrinterName?.Trim(),
            BillPaperWidthMm = settings.BillPaperWidthMm is 58 or 80 ? settings.BillPaperWidthMm : 80,
            UseEscPosThermalPrint = settings.UseEscPosThermalPrint,
            DailyTicketDate = string.IsNullOrWhiteSpace(settings.DailyTicketDate)
                ? Current.DailyTicketDate
                : settings.DailyTicketDate.Trim(),
            DailyTicketNext = settings.DailyTicketNext > 0 ? settings.DailyTicketNext : Current.DailyTicketNext,
        };

        if (Current.DailyTicketNext < 1)
        {
            Current.DailyTicketNext = 1;
        }

        File.WriteAllText(_path, JsonSerializer.Serialize(Current, JsonOptions));
        SettingsChanged?.Invoke();
    }

    public int PeekNextDailyTicketNumber()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var next = string.Equals(Current.DailyTicketDate, today, StringComparison.Ordinal)
            ? Current.DailyTicketNext
            : 1;
        return next < 1 ? 1 : next;
    }

    public int ReserveNextDailyTicketNumber()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var next = PeekNextDailyTicketNumber();

        var assigned = next;
        Save(new DesktopLocalSettings
        {
            ThermalPrinterName = Current.ThermalPrinterName,
            BillPaperWidthMm = Current.BillPaperWidthMm,
            UseEscPosThermalPrint = Current.UseEscPosThermalPrint,
            DailyTicketDate = today,
            DailyTicketNext = assigned + 1,
        });
        return assigned;
    }

    private DesktopLocalSettings Load(DesktopOptions defaults, string? uiThermalPrinter)
    {
        DesktopLocalSettings? loaded = null;
        if (File.Exists(_path))
        {
            try
            {
                loaded = JsonSerializer.Deserialize<DesktopLocalSettings>(File.ReadAllText(_path), JsonOptions);
            }
            catch
            {
                // ignore corrupt file
            }
        }

        return new DesktopLocalSettings
        {
            ThermalPrinterName = FirstNonEmpty(
                loaded?.ThermalPrinterName,
                uiThermalPrinter,
                defaults.ThermalPrinterName),
            BillPaperWidthMm = loaded?.BillPaperWidthMm is 58 or 80
                ? loaded.BillPaperWidthMm
                : defaults.BillPaperWidthMm,
            UseEscPosThermalPrint = loaded?.UseEscPosThermalPrint ?? defaults.UseEscPosThermalPrint,
            DailyTicketDate = loaded?.DailyTicketDate?.Trim() ?? string.Empty,
            DailyTicketNext = loaded?.DailyTicketNext > 0 ? loaded.DailyTicketNext : 1,
        };
    }

    private static string? FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }
        }

        return null;
    }
}