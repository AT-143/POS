using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Printing.Transport;

/// <summary>Placeholder — implement on MAUI Android with platform Bluetooth SPP.</summary>
public sealed class AndroidBluetoothPrinterTransport : IPrinterTransport
{
    public bool CanHandle(PrinterEndpoint endpoint) =>
        endpoint.ConnectionType is PrinterConnectionType.AndroidBluetooth;

    public Task<PrintSendResult> SendAsync(PrinterEndpoint endpoint, byte[] payload, CancellationToken cancellationToken = default) =>
        Task.FromResult(new PrintSendResult(false,
            "Android Bluetooth printing is routed through the mobile client. Pair in Android printer settings."));

    public Task<PrintSendResult> ProbeAsync(PrinterEndpoint endpoint, CancellationToken cancellationToken = default) =>
        Task.FromResult(new PrintSendResult(true, StatusDetail: "Android Bluetooth transport registered (client-side)."));
}