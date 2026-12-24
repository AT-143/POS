using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Android.Services;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Printing;
using RestaurantPOS.Printing.Models;
using RestaurantPOS.Printing.Rendering;

namespace RestaurantPOS.Android.ViewModels;

public partial class SettingsViewModel(
    IOptions<MobileClientOptions> options,
    IDeviceSettingsService settings,
    IMobileApiEndpoints endpoints,
    IBranchPosApiClient branchApi,
    IMobilePrintService printService,
    IApiSession session) : ObservableObject
{
    [ObservableProperty]
    private string _branchApiUrl = options.Value.BranchApiBaseUrl;

    [ObservableProperty]
    private string _cloudApiUrl = options.Value.CloudApiBaseUrl;

    [ObservableProperty]
    private string _bluetoothMac = string.Empty;

    [ObservableProperty]
    private string _lanPrinterHost = "192.168.1.50";

    [ObservableProperty]
    private string _lanPrinterPort = "9100";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public async Task InitializeAsync()
    {
        await endpoints.LoadFromDeviceSettingsAsync().ConfigureAwait(false);
        BranchApiUrl = endpoints.BranchApiBaseUrl;
        CloudApiUrl = endpoints.CloudApiBaseUrl;
    }

    [RelayCommand]
    private async Task SaveUrlsAsync()
    {
        await endpoints.SaveAsync(BranchApiUrl, CloudApiUrl).ConfigureAwait(false);
        StatusMessage = "Branch and Cloud URLs saved.";
    }

    [RelayCommand]
    private async Task TestLanPrintAsync()
    {
        if (!int.TryParse(LanPrinterPort, out var port))
        {
            StatusMessage = "Invalid port";
            return;
        }

        var payload = System.Text.Encoding.UTF8.GetBytes("*** Restaurant POS test print ***\n\n");
        var ok = await printService.PrintLanAsync(LanPrinterHost, port, payload).ConfigureAwait(false);
        StatusMessage = ok ? "LAN test print sent." : "LAN print failed.";
    }

    [RelayCommand]
    private async Task TestBluetoothPrintAsync()
    {
        if (string.IsNullOrWhiteSpace(BluetoothMac))
        {
            StatusMessage = "Enter paired printer MAC address.";
            return;
        }

        var payload = System.Text.Encoding.UTF8.GetBytes("*** Restaurant POS Bluetooth test ***\n\n");
        var ok = await printService.PrintBluetoothAsync(BluetoothMac, payload).ConfigureAwait(false);
        StatusMessage = ok ? "Bluetooth test print sent." : "Bluetooth print failed.";
    }

    [RelayCommand]
    private async Task PrintSampleKotAsync()
    {
        var printers = await branchApi.GetPrintersAsync().ConfigureAwait(false);
        var lan = printers.FirstOrDefault(printer => printer.ConnectionType is "AndroidLan" or "TcpRaw9100");
        var document = new KotPrintDocument
        {
            TicketNumber = "TEST-KOT",
            OrderNumber = "MB-TEST",
            TokenNumber = "T001",
            KitchenStation = "Kitchen",
            Lines =
            [
                new KotPrintLine { ItemName = "Masala Dosa", Quantity = 2 },
            ],
        };
        var render = KotTicketRenderer.RenderEscPos(document, 80);

        if (lan is not null && !string.IsNullOrWhiteSpace(lan.Address))
        {
            var parts = lan.Address.Split(':');
            var host = parts[0];
            var port = parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : 9100;
            await printService.PrintLanAsync(host, port, render).ConfigureAwait(false);
            StatusMessage = "Sample KOT sent to branch LAN printer.";
            return;
        }

        StatusMessage = "No LAN printer configured on branch.";
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        session.Clear();
        await settings.SetAsync("access_token", string.Empty).ConfigureAwait(false);
        StatusMessage = "Logged out. Restart app to sign in again.";
    }
}