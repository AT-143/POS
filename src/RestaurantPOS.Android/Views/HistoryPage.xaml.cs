using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class HistoryPage : ContentPage
{
    public HistoryPage(HistoryViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is HistoryViewModel vm)
        {
            vm.RefreshCommand.Execute(null);
        }
    }
}