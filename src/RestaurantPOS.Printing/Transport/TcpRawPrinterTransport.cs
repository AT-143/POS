using System.Net.Sockets;
using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Printing.Transport;

public sealed class TcpRawPrinterTransport : IPrinterTransport
{
    public bool CanHandle(PrinterEndpoint endpoint) =>
        endpoint.ConnectionType is PrinterConnectionType.TcpRaw9100 or PrinterConnectionType.AndroidLan;

    public async Task<PrintSendResult> SendAsync(PrinterEndpoint endpoint, byte[] payload, CancellationToken cancellationToken = default)
    {
        try
        {
            var (host, port) = ParseAddress(endpoint.Address);
            using var client = new TcpClient();
            await client.ConnectAsync(host, port, cancellationToken).ConfigureAwait(false);
            await using var stream = client.GetStream();
            await stream.WriteAsync(payload, cancellationToken).ConfigureAwait(false);
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            return new PrintSendResult(true, StatusDetail: "Sent via TCP 9100");
        }
        catch (Exception ex)
        {
            return new PrintSendResult(false, ex.Message);
        }
    }

    public async Task<PrintSendResult> ProbeAsync(PrinterEndpoint endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            var (host, port) = ParseAddress(endpoint.Address);
            using var client = new TcpClient();
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            connectCts.CancelAfter(TimeSpan.FromSeconds(3));
            await client.ConnectAsync(host, port, connectCts.Token).ConfigureAwait(false);
            return new PrintSendResult(true, StatusDetail: "TCP reachable");
        }
        catch (Exception ex)
        {
            return new PrintSendResult(false, ex.Message);
        }
    }

    private static (string Host, int Port) ParseAddress(string address)
    {
        var parts = (address ?? string.Empty).Split(':', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 && int.TryParse(parts[1], out var port))
        {
            return (parts[0], port);
        }

        return (address ?? "127.0.0.1", 9100);
    }
}