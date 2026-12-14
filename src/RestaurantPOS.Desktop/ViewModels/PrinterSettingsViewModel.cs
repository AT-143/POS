using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Printing.Discovery;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class PrinterSettingsViewModel : ViewModelBase
{
    private readonly IBranchKitchenClient _branchKitchen;
    private readonly IApiSession _session;

    public PrinterSettingsViewModel(IBranchKitchenClient branchKitchen, IApiSession session)
    {
        _branchKitchen = branchKitchen;
        _session = session;
        _ = LoadAsync();
    }

    public ObservableCollection<PrinterDto> Printers { get; } = [];

    public ObservableCollection<PrintJobDto> RecentJobs { get; } = [];

    public ObservableCollection<string> DiscoveredPrinters { get; } = [];

    [ObservableProperty]
    private PrinterDto? _selectedPrinter;

    [ObservableProperty]
    private string _statusMessage = "Configure USB, LAN, and kitchen printers for this branch.";

    [ObservableProperty]
    private string _editName = string.Empty;

    [ObservableProperty]
    private string _editAddress = string.Empty;

    [ObservableProperty]
    private string _editConnectionType = "TcpRaw9100";

    [ObservableProperty]
    private int _editPaperWidth = 80;

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_session.IsAuthenticated)
        {
            StatusMessage = "Sign in under Settings to manage branch printers. Local discovery still available.";
            foreach (var name in WindowsPrinterDiscovery.ListInstalledPrinters())
            {
                DiscoveredPrinters.Add(name);
            }

            return;
        }

        Printers.Clear();
        foreach (var printer in await _branchKitchen.GetPrintersAsync().ConfigureAwait(true))
        {
            Printers.Add(printer);
        }

        RecentJobs.Clear();
        foreach (var job in await _branchKitchen.GetPrintJobsAsync().ConfigureAwait(true))
        {
            RecentJobs.Add(job);
        }

        DiscoveredPrinters.Clear();
        foreach (var name in await _branchKitchen.DiscoverWindowsPrintersAsync().ConfigureAwait(true))
        {
            DiscoveredPrinters.Add(name);
        }

        StatusMessage = $"Loaded {Printers.Count} printer(s).";
    }

    partial void OnSelectedPrinterChanged(PrinterDto? value)
    {
        if (value is null)
        {
            return;
        }

        EditName = value.Name;
        EditAddress = value.Address;
        EditConnectionType = value.ConnectionType;
        EditPaperWidth = value.PaperWidthMm;
    }

    [RelayCommand]
    private async Task TestPrintAsync()
    {
        if (SelectedPrinter is null)
        {
            StatusMessage = "Select a printer first.";
            return;
        }

        if (!_session.IsAuthenticated)
        {
            StatusMessage = "Sign in to queue a test print on the branch print worker.";
            return;
        }

        var job = await _branchKitchen.TestPrintAsync(SelectedPrinter.Id).ConfigureAwait(true);
        StatusMessage = job is null ? "Test print failed to queue." : $"Test print queued ({job.Status}).";
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task SavePrinterAsync()
    {
        if (!_session.IsAuthenticated)
        {
            StatusMessage = "Sign in to save printer configuration to the branch.";
            return;
        }

        var request = new UpsertPrinterRequest(
            EditName,
            EditConnectionType,
            EditAddress,
            EditPaperWidth,
            IsBillingPrinter: EditConnectionType.Contains("Spooler", StringComparison.OrdinalIgnoreCase),
            IsKitchenPrinter: EditConnectionType.Contains("Tcp", StringComparison.OrdinalIgnoreCase),
            KitchenStationId: null,
            SupportsCashDrawer: true,
            OpenCashDrawerOnReceipt: false,
            IsActive: true);

        var saved = await _branchKitchen.SavePrinterAsync(request, SelectedPrinter?.Id).ConfigureAwait(true);
        StatusMessage = saved is null ? "Save failed." : $"Saved printer {saved.Name}.";
        await LoadAsync().ConfigureAwait(true);
    }
}