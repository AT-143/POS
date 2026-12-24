using System.Windows;
using System.Windows.Controls;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class ReportsView
{
    private bool _initialLoadStarted;

    public ReportsView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => TryStartInitialLoad();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e) => TryStartInitialLoad();

    private void TryStartInitialLoad()
    {
        if (_initialLoadStarted || DataContext is not ReportsViewModel viewModel)
        {
            return;
        }

        _initialLoadStarted = true;
        _ = viewModel.LoadCommand.ExecuteAsync(null);
    }
}