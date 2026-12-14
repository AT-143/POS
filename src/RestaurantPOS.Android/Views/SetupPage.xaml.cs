using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android.Views;

public partial class SetupPage : ContentPage
{
    public SetupPage(SetupViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SetupViewModel vm)
        {
            vm.LoadBranchesCommand.Execute(null);
        }
    }
}