using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Client.Persistence;

namespace RestaurantPOS.Client.Services;

public interface IDeviceSettingsService
{
    Task<string?> GetAsync(string key, CancellationToken cancellationToken = default);

    Task SetAsync(string key, string value, CancellationToken cancellationToken = default);
}

public sealed class DeviceSettingsService(MobilePosDbContext db) : IDeviceSettingsService
{
    public async Task<string?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        var record = await db.DeviceSettings.AsNoTracking().FirstOrDefaultAsync(entry => entry.Key == key, cancellationToken)
            .ConfigureAwait(false);
        return record?.Value;
    }

    public async Task SetAsync(string key, string value, CancellationToken cancellationToken = default)
    {
        var record = await db.DeviceSettings.FirstOrDefaultAsync(entry => entry.Key == key, cancellationToken)
            .ConfigureAwait(false);
        if (record is null)
        {
            db.DeviceSettings.Add(new DeviceSettingsRecord { Key = key, Value = value });
        }
        else
        {
            record.Value = value;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}