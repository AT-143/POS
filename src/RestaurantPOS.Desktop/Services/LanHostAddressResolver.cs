using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace RestaurantPOS.Desktop.Services;

public static class LanHostAddressResolver
{
    public static string? TryGetPreferredIPv4()
    {
        foreach (var network in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (network.OperationalStatus != OperationalStatus.Up)
            {
                continue;
            }

            if (network.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
            {
                continue;
            }

            var props = network.GetIPProperties();
            foreach (var address in props.UnicastAddresses)
            {
                if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                {
                    continue;
                }

                if (IPAddress.IsLoopback(address.Address))
                {
                    continue;
                }

                var bytes = address.Address.GetAddressBytes();
                if (bytes.Length == 4 && bytes[0] == 169 && bytes[1] == 254)
                {
                    continue;
                }

                return address.Address.ToString();
            }
        }

        return null;
    }

    public static string BuildLanBaseUrl(int port)
    {
        var host = TryGetPreferredIPv4() ?? "127.0.0.1";
        return $"http://{host}:{port}";
    }
}