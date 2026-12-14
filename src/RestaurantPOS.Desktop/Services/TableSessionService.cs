namespace RestaurantPOS.Desktop.Services;

public sealed class TableSessionService : ITableSessionService
{
    public int? ActiveTableNumber { get; private set; }

    public event EventHandler? SessionChanged;

    public void SelectTable(int tableNumber)
    {
        if (tableNumber is < 1 or > ITableOrderStore.TableCount)
        {
            throw new ArgumentOutOfRangeException(nameof(tableNumber));
        }

        ActiveTableNumber = tableNumber;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearSession()
    {
        ActiveTableNumber = null;
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }
}