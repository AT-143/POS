using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SettingsViewModel vm)
        {
            _ = vm.InitializeAsync();
        }
    }
}