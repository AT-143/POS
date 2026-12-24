using System.Text.Json;
using Microsoft.Extensions.Options;
using RestaurantPOS.Contracts.Waiters;
using RestaurantPOS.Desktop.Configuration;

namespace RestaurantPOS.Desktop.Services;

public sealed class WaiterPairingPayloadBuilder(IOptions<DesktopOptions> options)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public WaiterPairingPayload Build()
    {
        var opts = options.Value;
        var branch = LanHostAddressResolver.BuildLanBaseUrl(5030);
        var cloud = LanHostAddressResolver.BuildLanBaseUrl(5031);
        return new WaiterPairingPayload(1, branch, cloud, opts.TerminalName);
    }

    public string BuildJson() => JsonSerializer.Serialize(Build(), JsonOptions);
}