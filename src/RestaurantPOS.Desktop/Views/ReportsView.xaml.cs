using System.Windows;
using System.Windows.Controls;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class ReportsView
{
    private bool _initialLoadStarted;

    public ReportsView() => InitializeComponent();

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_initialLoadStarted || DataContext is not ReportsViewModel viewModel)
        {
            return;
        }

        _initialLoadStarted = true;
        await viewModel.LoadCommand.ExecuteAsync(null).ConfigureAwait(true);
    }
}