namespace RestaurantPOS.Domain.Enums;

public enum KotTicketStatus
{
    Pending = 0,
    SentToKitchen = 1,
    Preparing = 2,
    Ready = 3,
    Served = 4,
    Cancelled = 5,
}