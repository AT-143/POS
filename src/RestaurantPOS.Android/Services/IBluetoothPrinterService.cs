namespace RestaurantPOS.Android.Services;

public interface IBluetoothPrinterService
{
    Task<bool> SendAsync(string deviceAddress, byte[] payload, CancellationToken cancellationToken = default);
}