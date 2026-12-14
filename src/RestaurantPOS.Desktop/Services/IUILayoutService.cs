namespace RestaurantPOS.Desktop.Services;

public interface IUILayoutService
{
    double WindowWidth { get; set; }

    bool ShowCategoryRail { get; }

    bool IsWideLayout { get; }

    event EventHandler? LayoutChanged;
}