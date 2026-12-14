using RestaurantPOS.Client.Services;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Printing.Models;
using RestaurantPOS.Printing.Transport;

namespace RestaurantPOS.Android.Services;

public interface IMobilePrintService
{
    Task<bool> PrintLanAsync(string host, int port, byte[] payload, CancellationToken cancellationToken = default);

    Task<bool> PrintBluetoothAsync(string macAddress, byte[] payload, CancellationToken cancellationToken = default);
}

public sealed class MobilePrintService(
    IBluetoothPrinterService bluetoothPrinter,
    TcpRawPrinterTransport tcpTransport) : IMobilePrintService
{
    public async Task<bool> PrintLanAsync(string host, int port, byte[] payload, CancellationToken cancellationToken = default)
    {
        var endpoint = new PrinterEndpoint
        {
            ConnectionType = PrinterConnectionType.AndroidLan,
            Address = $"{host}:{port}",
        };

        var result = await tcpTransport.SendAsync(endpoint, payload, cancellationToken).ConfigureAwait(false);
        return result.Success;
    }

    public Task<bool> PrintBluetoothAsync(string macAddress, byte[] payload, CancellationToken cancellationToken = default) =>
        bluetoothPrinter.SendAsync(macAddress, payload, cancellationToken);
}