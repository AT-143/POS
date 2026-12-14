namespace RestaurantPOS.Desktop.ViewModels;

public sealed class UpdatesViewModel : ViewModelBase
{
    public string Title => "Check Updates";

    public string CurrentVersion => "0.1.0-dev";

    public string Message => "You are running the development POS shell. Updates will be delivered via the cloud admin portal.";
}