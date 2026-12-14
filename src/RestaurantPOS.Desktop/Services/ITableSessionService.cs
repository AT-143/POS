namespace RestaurantPOS.Desktop.Services;

public interface ITableSessionService
{
    int? ActiveTableNumber { get; }

    void SelectTable(int tableNumber);

    void ClearSession();

    event EventHandler? SessionChanged;
}