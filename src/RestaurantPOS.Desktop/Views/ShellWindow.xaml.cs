using System.Windows;
using RestaurantPOS.Desktop.Services;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class ShellWindow
{
    private readonly IUILayoutService _layout;

    public ShellWindow(ShellViewModel viewModel, IUILayoutService layout)
    {
        _layout = layout;
        InitializeComponent();
        DataContext = viewModel;
        WindowStartupBounds.Apply(this);
        Loaded += (_, _) => _layout.WindowWidth = ActualWidth;
        SizeChanged += (_, _) => _layout.WindowWidth = ActualWidth;
    }
}