namespace RestaurantPOS.Domain.Constants;

public static class PermissionCodes
{
    public const string OrganizationsRead = "organizations.read";
    public const string OrganizationsWrite = "organizations.write";
    public const string BranchesRead = "branches.read";
    public const string BranchesWrite = "branches.write";
    public const string UsersRead = "users.read";
    public const string UsersWrite = "users.write";
    public const string DevicesRegister = "devices.register";
    public const string CatalogWrite = "catalog.write";
    public const string OrdersWrite = "orders.write";
    public const string BillsWrite = "bills.write";
    public const string ReportsRead = "reports.read";
    public const string PrintersWrite = "printers.write";
    public const string KitchenRead = "kitchen.read";

    public static IReadOnlyList<string> All { get; } =
    [
        OrganizationsRead,
        OrganizationsWrite,
        BranchesRead,
        BranchesWrite,
        UsersRead,
        UsersWrite,
        DevicesRegister,
        CatalogWrite,
        OrdersWrite,
        BillsWrite,
        ReportsRead,
        PrintersWrite,
        KitchenRead,
    ];
}