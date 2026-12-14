using System.Windows.Controls;
using RestaurantPOS.Desktop.ViewModels;

namespace RestaurantPOS.Desktop.Views;

public partial class SettingsView
{
    public SettingsView() => InitializeComponent();

    private void SettingsView_OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel viewModel
            && string.IsNullOrEmpty(PasswordBox.Password)
            && !string.IsNullOrEmpty(viewModel.LoginPassword))
        {
            PasswordBox.Password = viewModel.LoginPassword;
        }
    }

    private void PasswordBox_OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.LoginPassword = passwordBox.Password;
        }
    }
}