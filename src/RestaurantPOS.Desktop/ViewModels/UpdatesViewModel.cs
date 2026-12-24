using System.Reflection;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed class UpdatesViewModel : ViewModelBase
{
    public string Title => "Check Updates";

    public string CurrentVersion =>
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)
        ?? "1.3.0";

    public string Message => "You are running the development POS shell. Updates will be delivered via the cloud admin portal.";
}