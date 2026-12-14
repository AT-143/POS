using RestaurantPOS.Android.ViewModels;

namespace RestaurantPOS.Android;

public partial class AppShell : Shell
{
    private readonly ShellViewModel _shellViewModel;

    public AppShell(ShellViewModel shellViewModel)
    {
        _shellViewModel = shellViewModel;
        BindingContext = shellViewModel;
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _shellViewModel.Attach();
    }

    protected override void OnDisappearing()
    {
        _shellViewModel.Detach();
        base.OnDisappearing();
    }
}