using System.Collections.Concurrent;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Contracts.Waiters;

namespace RestaurantPOS.Infrastructure.Services.Waiters;

public sealed class WaiterPresenceService(ITenantContext tenantContext) : IWaiterPresenceService
{
    private static readonly TimeSpan OnlineWindow = TimeSpan.FromSeconds(90);

    private static readonly ConcurrentDictionary<string, PresenceEntry> Store = new();

    public Task<IReadOnlyList<WaiterPresenceDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var (organizationId, branchId) = RequireTenant();
        var prefix = BuildKeyPrefix(organizationId, branchId);
        var now = DateTimeOffset.UtcNow;

        var rows = Store.Values
            .Where(entry => entry.Key.StartsWith(prefix, StringComparison.Ordinal))
            .Select(entry => ToDto(entry, now))
            .OrderByDescending(row => row.IsConnected)
            .ThenBy(row => row.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return Task.FromResult<IReadOnlyList<WaiterPresenceDto>>(rows);
    }

    public Task<WaiterPresenceDto> RecordHeartbeatAsync(
        WaiterPresenceHeartbeatRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceKey))
        {
            throw new ArgumentException("Device key is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            throw new ArgumentException("Display name is required.", nameof(request));
        }

        var (organizationId, branchId) = RequireTenant();
        var key = BuildKey(organizationId, branchId, request.DeviceKey.Trim());
        var now = DateTimeOffset.UtcNow;
        var entry = new PresenceEntry(
            key,
            request.DeviceKey.Trim(),
            request.DisplayName.Trim(),
            now);
        var stored = Store.AddOrUpdate(
            key,
            entry,
            (_, existing) => existing with
            {
                LastSeenUtc = now,
                DisplayName = request.DisplayName.Trim(),
            });

        return Task.FromResult(ToDto(stored, now));
    }

    private static WaiterPresenceDto ToDto(PresenceEntry entry, DateTimeOffset now) =>
        new(
            entry.DeviceKey,
            entry.DisplayName,
            entry.LastSeenUtc,
            now - entry.LastSeenUtc <= OnlineWindow);

    private static string BuildKeyPrefix(Guid organizationId, Guid branchId) =>
        $"{organizationId:N}:{branchId:N}:";

    private static string BuildKey(Guid organizationId, Guid branchId, string deviceKey) =>
        $"{BuildKeyPrefix(organizationId, branchId)}{deviceKey}";

    private (Guid OrganizationId, Guid BranchId) RequireTenant()
    {
        if (tenantContext.OrganizationId is null || tenantContext.BranchId is null)
        {
            throw new InvalidOperationException("Branch tenant context is not available.");
        }

        return (tenantContext.OrganizationId.Value, tenantContext.BranchId.Value);
    }

    private sealed record PresenceEntry(
        string Key,
        string DeviceKey,
        string DisplayName,
        DateTimeOffset LastSeenUtc);
}