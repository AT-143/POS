using Android.Bluetooth;
using Java.Util;
using RestaurantPOS.Android.Services;

namespace RestaurantPOS.Android.Platforms.Android.Services;

public sealed class BluetoothPrinterService : IBluetoothPrinterService
{
    public async Task<bool> SendAsync(string deviceAddress, byte[] payload, CancellationToken cancellationToken = default)
    {
        var adapter = BluetoothAdapter.DefaultAdapter;
        if (adapter is null || !adapter.IsEnabled)
        {
            return false;
        }

        var device = adapter.GetRemoteDevice(deviceAddress);
        if (device is null)
        {
            return false;
        }

        BluetoothSocket? socket = null;
        try
        {
            socket = device.CreateRfcommSocketToServiceRecord(UUID.FromString("00001101-0000-1000-8000-00805F9B34FB"));
            await socket.ConnectAsync().ConfigureAwait(false);
            await socket.OutputStream.WriteAsync(payload.AsMemory(0, payload.Length), cancellationToken).ConfigureAwait(false);
            await socket.OutputStream.FlushAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            try
            {
                socket?.Close();
            }
            catch
            {
                // ignored
            }
        }
    }
}