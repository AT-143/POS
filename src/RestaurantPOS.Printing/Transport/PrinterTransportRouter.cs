namespace RestaurantPOS.Printing.Transport;

public sealed class PrinterTransportRouter(IEnumerable<IPrinterTransport> transports)
{
    public Task<PrintSendResult> SendAsync(PrinterEndpoint endpoint, byte[] payload, CancellationToken cancellationToken = default)
    {
        var transport = transports.FirstOrDefault(t => t.CanHandle(endpoint))
            ?? throw new InvalidOperationException($"No transport for connection type {endpoint.ConnectionType}.");
        return transport.SendAsync(endpoint, payload, cancellationToken);
    }

    public Task<PrintSendResult> ProbeAsync(PrinterEndpoint endpoint, CancellationToken cancellationToken = default)
    {
        var transport = transports.FirstOrDefault(t => t.CanHandle(endpoint))
            ?? throw new InvalidOperationException($"No transport for connection type {endpoint.ConnectionType}.");
        return transport.ProbeAsync(endpoint, cancellationToken);
    }
}