namespace RestaurantPOS.Application.Hosting;

public enum RestaurantPosHostRole
{
    CloudApi = 1,
    BranchApi = 2,
    SyncWorker = 3,
    PrintWorker = 4,
    AdminPortal = 5,
    WindowsDesktop = 6,
    AndroidClient = 7,
}