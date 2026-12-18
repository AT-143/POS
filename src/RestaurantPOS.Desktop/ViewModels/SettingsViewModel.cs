using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class SettingsViewModel : ViewModelBase
{
    private readonly IAuthClient _authClient;
    private readonly IApiSession _session;
    private readonly IDesktopLocalSettingsStore _localSettings;
    private readonly IUiThemeService _uiTheme;
    private readonly IThermalReceiptPrintService _thermalPrint;
    private readonly DesktopOptions _desktopOptions;
    private readonly DemoActivityStore _demoActivity;
    private readonly ICloudBillingClient _cloudBilling;
    private readonly ILocalBillArchiveService _billArchive;
    private readonly ICloudBillSyncService _cloudBillSync;
    private readonly ICloudCatalogSyncService _cloudCatalogSync;

    public SettingsViewModel(
        IAuthClient authClient,
        IApiSession session,
        IOptions<DesktopOptions> options,
        IDesktopLocalSettingsStore localSettings,
        IUiThemeService uiTheme,
        IThermalReceiptPrintService thermalPrint,
        DemoActivityStore demoActivity,
        ICloudBillingClient cloudBilling,
        ILocalBillArchiveService billArchive,
        ICloudBillSyncService cloudBillSync,
        ICloudCatalogSyncService cloudCatalogSync)
    {
        _authClient = authClient;
        _session = session;
        _localSettings = localSettings;
        _uiTheme = uiTheme;
        _thermalPrint = thermalPrint;
        _desktopOptions = options.Value;
        _demoActivity = demoActivity;
        _cloudBilling = cloudBilling;
        _billArchive = billArchive;
        _cloudBillSync = cloudBillSync;
        _cloudCatalogSync = cloudCatalogSync;

        var desktop = options.Value;
        BranchApiBaseUrl = desktop.BranchApiBaseUrl;
        CloudApiBaseUrl = desktop.CloudApiBaseUrl;
        UseSampleCatalog = desktop.UseSampleCatalog;

        foreach (var printer in ThermalPrinterDiscovery.OrderForPicker(_thermalPrint.ListInstalledPrinters()))
        {
            InstalledPrinters.Add(printer);
        }

        var local = _localSettings.Current;
        ThermalPrinterName = local.ThermalPrinterName
            ?? ThermalPrinterDiscovery.TryGuessTvsPrinter(InstalledPrinters)
            ?? string.Empty;
        SelectedPaperWidthMm = local.BillPaperWidthMm;
        UseEscPosThermalPrint = local.UseEscPosThermalPrint;

        if (!string.IsNullOrWhiteSpace(desktop.CloudSyncEmail))
        {
            LoginEmail = desktop.CloudSyncEmail;
        }

        if (!string.IsNullOrWhiteSpace(desktop.CloudSyncPassword))
        {
            LoginPassword = desktop.CloudSyncPassword;
        }

        if (_session.IsAuthenticated && !string.IsNullOrWhiteSpace(LoginEmail))
        {
            StatusMessage = $"Signed in as {LoginEmail}.";
        }
        else
        {
            StatusMessage = desktop.UseCloudMenuAndBills && !desktop.UseSampleCatalog
                ? "Cloud menu sync uses .env.local automatically; login here is optional."
                : "Configure branch connection or use sample catalog.";
        }
    }

    public ObservableCollection<string> InstalledPrinters { get; } = [];

    public void RefreshInstalledPrinters()
    {
        InstalledPrinters.Clear();
        foreach (var printer in ThermalPrinterDiscovery.OrderForPicker(_thermalPrint.ListInstalledPrinters()))
        {
            InstalledPrinters.Add(printer);
        }
    }

    public IReadOnlyList<int> PaperWidthOptions { get; } = [58, 80];

    [ObservableProperty]
    private string _branchApiBaseUrl = string.Empty;

    [ObservableProperty]
    private string _cloudApiBaseUrl = string.Empty;

    [ObservableProperty]
    private bool _useSampleCatalog;

    [ObservableProperty]
    private string _thermalPrinterName = string.Empty;

    [ObservableProperty]
    private int _selectedPaperWidthMm = 80;

    [ObservableProperty]
    private bool _useEscPosThermalPrint = true;

    [ObservableProperty]
    private string _loginEmail = string.Empty;

    [ObservableProperty]
    private string _loginPassword = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Configure branch connection or use sample catalog.";

    public bool IsAuthenticated => _session.IsAuthenticated;

    [RelayCommand]
    private void SaveThermalSettings()
    {
        var ticket = _localSettings.Current;
        _localSettings.Save(new DesktopLocalSettings
        {
            ThermalPrinterName = string.IsNullOrWhiteSpace(ThermalPrinterName) ? null : ThermalPrinterName.Trim(),
            BillPaperWidthMm = SelectedPaperWidthMm,
            UseEscPosThermalPrint = UseEscPosThermalPrint,
            DailyTicketDate = ticket.DailyTicketDate,
            DailyTicketNext = ticket.DailyTicketNext,
        });

        var prefs = _uiTheme.Preferences;
        prefs.ThermalPrinterName = _localSettings.Current.ThermalPrinterName;
        _uiTheme.Apply(prefs);
        _uiTheme.Save();

        StatusMessage = string.IsNullOrWhiteSpace(_localSettings.Current.ThermalPrinterName)
            ? "Thermal settings saved. Pick a printer name for ESC/POS billing."
            : $"Thermal printer saved: {_localSettings.Current.ThermalPrinterName} ({_localSettings.Current.BillPaperWidthMm}mm).";
    }

    [RelayCommand]
    private void TestThermalPrint()
    {
        var printer = ThermalPrinterName?.Trim();
        if (string.IsNullOrWhiteSpace(printer))
        {
            StatusMessage = "Enter or select a thermal printer name first, then Save.";
            return;
        }

        var sample = """
                         **Chittibabu Kodi Pulav**
                    **Samarlakota, Andhra Pradesh**
            ------------------------------------------------
            Date: 09-12-26 19:54
            Order Type: Dine In
            Bill No.: 1
            **Token No.: T001**
            ------------------------------------------
            Item              Qty.   Price    Amount
            Masala Dosa          1  120.00    126.00
            ------------------------------------------
            **Total Qty: 1**
            Sub Total                              120.00
            CGST@2.5 2.5%                            3.00
            SGST@2.5 2.5%                            3.00
            ------------------------------------------
            **Grand Total**                      **₹ 126.00**
            
            **Thanks & Visit Again**
            """;

        var result = _thermalPrint.TryPrintRaw(sample, SelectedPaperWidthMm, printer);
        StatusMessage = result.Message;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(LoginEmail) || string.IsNullOrWhiteSpace(LoginPassword))
        {
            StatusMessage = "Enter email and password.";
            return;
        }

        try
        {
            StatusMessage = "Signing in...";
            var response = await _authClient.LoginAsync(LoginEmail.Trim(), LoginPassword).ConfigureAwait(true);
            if (response is null)
            {
                StatusMessage = "Login failed. Check cloud API is running and RESTAURANTPOS_SEED_ADMIN_PASSWORD in .env.local.";
                return;
            }

            _session.SetTokens(response.AccessToken, response.RefreshToken);
            OnPropertyChanged(nameof(IsAuthenticated));
            StatusMessage = $"Signed in as {LoginEmail}.";

            if (_desktopOptions.UseCloudMenuAndBills)
            {
                try
                {
                    var catalogUploaded = await _cloudCatalogSync.DrainPendingAsync().ConfigureAwait(true);
                    await _cloudBillSync.DrainPendingBillsAsync().ConfigureAwait(true);
                    await _demoActivity.MergeFromCloudAndLocalAsync(_cloudBilling, _billArchive).ConfigureAwait(true);
                    if (catalogUploaded > 0)
                    {
                        StatusMessage = $"Signed in as {LoginEmail} — uploaded {catalogUploaded} menu change(s) to Neon.";
                    }
                }
                catch (Exception syncEx)
                {
                    StatusMessage = $"Signed in as {LoginEmail}, but sync failed: {syncEx.Message}";
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Login error: {ex.Message}";
        }
    }
}