namespace RestaurantPOS.Domain.Enums;

public enum PrintJobStatus
{
    Queued = 0,
    Printing = 1,
    Printed = 2,
    Failed = 3,
    Cancelled = 4,
}