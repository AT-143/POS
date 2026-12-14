namespace RestaurantPOS.Domain.Enums;

public enum OrderStatus
{
    Open = 0,
    InKitchen = 1,
    Ready = 2,
    Served = 3,
    Completed = 4,
    Cancelled = 5,
}