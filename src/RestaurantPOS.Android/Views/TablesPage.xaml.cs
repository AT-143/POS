using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class TablesPage : ContentPage
{
    public TablesPage(TablesViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TablesViewModel vm)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}