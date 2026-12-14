namespace RestaurantPOS.Domain.Enums;

public enum SyncStatus
{
    Pending = 0,
    InProgress = 1,
    Synchronized = 2,
    Conflict = 3,
    Failed = 4,
}