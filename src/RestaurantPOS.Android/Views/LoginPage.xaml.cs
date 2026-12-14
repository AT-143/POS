using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}