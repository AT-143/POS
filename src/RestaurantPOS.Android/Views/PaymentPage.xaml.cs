using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class PaymentPage : ContentPage
{
    public PaymentPage(PaymentViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}