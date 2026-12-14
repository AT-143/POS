using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class PosPage : ContentPage
{
    public PosPage(PosViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is PosViewModel vm)
        {
            vm.InitializeCommand.Execute(null);
        }
    }
}