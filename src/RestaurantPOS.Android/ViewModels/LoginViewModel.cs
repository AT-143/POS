using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Android.Views;
using Microsoft.Extensions.Options;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Auth;

namespace RestaurantPOS.Android.ViewModels;

public partial class LoginViewModel(
    IAuthApiClient authApi,
    IApiSession session,
    IDeviceSettingsService settings,
    IMobileApiEndpoints endpoints,
    IMobileApiHealthService health,
    IOptions<MobileClientOptions> options) : ObservableObject
{
    [ObservableProperty]
    private string _branchApiUrl = options.Value.BranchApiBaseUrl;

    [ObservableProperty]
    private string _cloudApiUrl = options.Value.CloudApiBaseUrl;

    [ObservableProperty]
    private string _email = "admin@demo.local";

    [ObservableProperty]
    private string _password = "Password123!";

    [ObservableProperty]
    private string _statusMessage = "Checking branch and cloud APIs…";

    [ObservableProperty]
    private bool _isBusy;

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            await endpoints.LoadFromDeviceSettingsAsync().ConfigureAwait(false);
            BranchApiUrl = endpoints.BranchApiBaseUrl;
            CloudApiUrl = endpoints.CloudApiBaseUrl;

            if (options.Value.GrantAccessWhenApisHealthy)
            {
                await TryAutoEnterAsync().ConfigureAwait(false);
                return;
            }

            StatusMessage = "Sign in with your cloud account (same Wi‑Fi as counter PC).";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task TryAutoEnterAsync()
    {
        if (!await health.AreBothApisHealthyAsync().ConfigureAwait(false))
        {
            StatusMessage = "APIs offline — enter URLs and sign in, or fix counter PC stack.";
            return;
        }

        StatusMessage = "APIs connected — opening…";
        var response = await authApi.IssueLanAccessAsync().ConfigureAwait(false);
        if (response is null)
        {
            StatusMessage = "Could not open LAN access. Try Sign in with admin@demo.local / Password123!.";
            return;
        }

        await CompleteSignInAsync(response).ConfigureAwait(false);
    }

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
            if (string.IsNullOrWhiteSpace(BranchApiUrl) || string.IsNullOrWhiteSpace(CloudApiUrl))
            {
                StatusMessage = "Enter Branch and Cloud API URLs.";
                return;
            }

            await endpoints.SaveAsync(BranchApiUrl, CloudApiUrl).ConfigureAwait(false);

            if (options.Value.GrantAccessWhenApisHealthy
                && await health.AreBothApisHealthyAsync().ConfigureAwait(false))
            {
                var lan = await authApi.IssueLanAccessAsync().ConfigureAwait(false);
                if (lan is not null)
                {
                    await CompleteSignInAsync(lan).ConfigureAwait(false);
                    return;
                }
            }

            var response = await authApi.LoginAsync(Email, Password).ConfigureAwait(false);
            if (response is null)
            {
                StatusMessage = "Login failed. Check cloud API URL and credentials.";
                return;
            }

            await CompleteSignInAsync(response).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CompleteSignInAsync(LoginResponse response)
    {
        await MobileSessionBootstrap.PersistLoginAsync(App.Services, response).ConfigureAwait(false);

        var savedBranch = await settings.GetAsync("branch_id").ConfigureAwait(false);
        if (Guid.TryParse(savedBranch, out var branchId) && response.OrganizationId is Guid organizationId)
        {
            session.SetBranch(organizationId, branchId);
        }

        StatusMessage = "Ready.";
        var needsSetup = session.BranchId is null && string.IsNullOrWhiteSpace(savedBranch);
        NavigateAfterSignIn(needsSetup);
    }

    private static void NavigateAfterSignIn(bool needsSetup)
    {
        if (Application.Current?.Windows.Count is not > 0)
        {
            return;
        }

        Application.Current.Windows[0].Page = needsSetup
            ? new NavigationPage(App.Services.GetRequiredService<SetupPage>())
            : App.Services.GetRequiredService<AppShell>();
    }
}