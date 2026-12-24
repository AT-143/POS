namespace RestaurantPOS.Application.Hosting;

/// <summary>Binds Kestrel on all interfaces so phones on LAN can reach Branch/Cloud APIs.</summary>
public static class LanApiBinding
{
    public static string ToListenUrl(string clientBaseUrl)
    {
        var trimmed = clientBaseUrl.Trim().TrimEnd('/');
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            return trimmed;
        }

        var host = uri.Host;
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || host == "127.0.0.1"
            || host == "::1")
        {
            host = "0.0.0.0";
        }

        var builder = new UriBuilder(uri) { Host = host };
        return builder.Uri.GetLeftPart(UriPartial.Authority);
    }
}