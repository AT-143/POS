using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Android.Views;
using RestaurantPOS.Client.Configuration;
using RestaurantPOS.Client.Services;
using RestaurantPOS.Client.Session;
using RestaurantPOS.Contracts.Auth;
using RestaurantPOS.Contracts.Tenancy;

namespace RestaurantPOS.Android.ViewModels;

public partial class SetupViewModel(
    IOptions<MobileClientOptions> options,
    ITenancyApiClient tenancyApi,
    IAuthApiClient authApi,
    IApiSession session,
    IDeviceSettingsService settings,
    IMobileApiEndpoints endpoints) : ObservableObject
{
    [ObservableProperty]
    private string _branchApiUrl = options.Value.BranchApiBaseUrl;

    [ObservableProperty]
    private string _cloudApiUrl = options.Value.CloudApiBaseUrl;

    [ObservableProperty]
    private string _registrationCode = string.Empty;

    [ObservableProperty]
    private string _deviceName = "Android POS";

    [ObservableProperty]
    private string _statusMessage = "Point the device at your branch Wi‑Fi servers.";

    [ObservableProperty]
    private BranchDto? _selectedBranch;

    public IList<BranchDto> Branches { get; } = [];

    public async Task InitializeAsync()
    {
        await endpoints.LoadFromDeviceSettingsAsync().ConfigureAwait(false);
        BranchApiUrl = endpoints.BranchApiBaseUrl;
        CloudApiUrl = endpoints.CloudApiBaseUrl;
    }

    [RelayCommand]
    private async Task LoadBranchesAsync()
    {
        if (session.OrganizationId is not Guid organizationId)
        {
            StatusMessage = "Sign in first.";
            return;
        }

        Branches.Clear();
        foreach (var branch in await tenancyApi.ListBranchesAsync(organizationId).ConfigureAwait(false))
        {
            Branches.Add(branch);
        }

        SelectedBranch = Branches.FirstOrDefault(branch => branch.IsActive);
        StatusMessage = Branches.Count == 0 ? "No branches returned." : $"Loaded {Branches.Count} branch(es).";
    }

    [RelayCommand]
    private async Task RegisterDeviceAsync()
    {
        if (session.OrganizationId is not Guid organizationId || SelectedBranch is null)
        {
            StatusMessage = "Select a branch.";
            return;
        }

        var deviceKey = await settings.GetAsync("device_key").ConfigureAwait(false) ?? Guid.NewGuid().ToString("N");
        await settings.SetAsync("device_key", deviceKey).ConfigureAwait(false);

        var request = new DeviceRegistrationRequest(
            organizationId,
            SelectedBranch.Id,
            deviceKey,
            DeviceName,
            "Android",
            RegistrationCode);

        var response = await authApi.RegisterDeviceAsync(request).ConfigureAwait(false);
        StatusMessage = response?.Message ?? "Device registration failed.";
    }

    [RelayCommand]
    private async Task SaveAndContinueAsync()
    {
        await endpoints.SaveAsync(BranchApiUrl, CloudApiUrl).ConfigureAwait(false);

        if (SelectedBranch is not null)
        {
            session.SetBranch(SelectedBranch.OrganizationId, SelectedBranch.Id);
            await settings.SetAsync("branch_id", SelectedBranch.Id.ToString()).ConfigureAwait(false);
        }

        StatusMessage = "API URLs saved.";

        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = App.Services.GetRequiredService<AppShell>();
        }
    }
}