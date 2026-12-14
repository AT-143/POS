using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}