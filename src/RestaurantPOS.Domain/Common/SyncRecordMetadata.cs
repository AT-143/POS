using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Common;

public sealed record SyncRecordMetadata(
    Guid Id,
    Guid OrganizationId,
    Guid? BranchId,
    Guid? DeviceId,
    Guid? UserId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    long Version,
    SyncStatus SyncStatus);