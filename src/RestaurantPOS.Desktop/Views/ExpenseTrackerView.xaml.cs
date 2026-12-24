using System.Windows.Controls;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class ExpenseTrackerView
{
    public ExpenseTrackerView() => InitializeComponent();

    private async void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ExpenseTrackerViewModel viewModel)
        {
            await viewModel.RefreshCommand.ExecuteAsync(null).ConfigureAwait(true);
        }
    }
}