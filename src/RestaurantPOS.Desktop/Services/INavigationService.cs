namespace RestaurantPOS.Desktop.Services;

public interface INavigationService
{
    object? CurrentViewModel { get; }

    string CurrentRoute { get; }

    event Action? CurrentViewModelChanged;

    void NavigateTo(string destination, bool preserveTableSession = false);
}