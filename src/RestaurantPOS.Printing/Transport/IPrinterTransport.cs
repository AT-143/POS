namespace RestaurantPOS.Printing.Transport;

public interface IPrinterTransport
{
    bool CanHandle(PrinterEndpoint endpoint);

    Task<PrintSendResult> SendAsync(PrinterEndpoint endpoint, byte[] payload, CancellationToken cancellationToken = default);

    Task<PrintSendResult> ProbeAsync(PrinterEndpoint endpoint, CancellationToken cancellationToken = default);
}