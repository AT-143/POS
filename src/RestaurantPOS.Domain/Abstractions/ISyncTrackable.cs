using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Abstractions;

/// <summary>
/// Cross-cutting sync metadata contract. Domain entities will implement this in later milestones.
/// </summary>
public interface ISyncTrackable
{
    Guid Id { get; }

    Guid OrganizationId { get; }

    Guid? BranchId { get; }

    Guid? DeviceId { get; }

    Guid? UserId { get; }

    DateTimeOffset CreatedAtUtc { get; }

    DateTimeOffset UpdatedAtUtc { get; }

    long Version { get; }

    SyncStatus SyncStatus { get; }
}