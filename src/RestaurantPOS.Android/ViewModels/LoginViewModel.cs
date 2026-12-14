using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;

namespace RestaurantPOS.Android.ViewModels;

public partial class LoginViewModel(
    IAuthApiClient authApi,
    IApiSession session,
    IDeviceSettingsService settings) : ObservableObject
{
    [ObservableProperty]
    private string _email = "admin@demo.local";

    [ObservableProperty]
    private string _password = "Password123!";

    [ObservableProperty]
    private string _statusMessage = "Sign in with your cloud account (reachable on branch LAN).";

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var response = await authApi.LoginAsync(Email, Password).ConfigureAwait(false);
            if (response is null)
            {
                StatusMessage = "Login failed. Check cloud API URL and credentials.";
                return;
            }

            session.ApplyLogin(response);
            await settings.SetAsync("access_token", response.AccessToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(response.RefreshToken))
            {
                await settings.SetAsync("refresh_token", response.RefreshToken).ConfigureAwait(false);
            }

            StatusMessage = "Signed in.";
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new NavigationPage(App.Services.GetRequiredService<SetupPage>());
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}