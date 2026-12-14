namespace RestaurantPOS.Desktop.Services;

public sealed class LayoutService : IUILayoutService
{
    private double _windowWidth = 1440;

    public double WindowWidth
    {
        get => _windowWidth;
        set
        {
            if (Math.Abs(_windowWidth - value) < 1)
            {
                return;
            }

            _windowWidth = value;
            LayoutChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool ShowCategoryRail => WindowWidth >= 900;

    public bool IsWideLayout => WindowWidth >= 1320;

    public event EventHandler? LayoutChanged;
}