using System.ComponentModel;

namespace RestaurantPOS.Desktop.Services;

public sealed class AppStatusService : IAppStatusService
{
    private string _networkStatus = "Checking…";
    private string _branchServerStatus = "Checking…";
    private string _cloudServerStatus = "Checking…";
    private string _cloudSyncStatus = "Idle";
    private int _pendingSyncCount;

    public string NetworkStatus => _networkStatus;

    public string BranchServerStatus => _branchServerStatus;

    public string CloudServerStatus => _cloudServerStatus;

    public string CloudSyncStatus => _cloudSyncStatus;

    public int PendingSyncCount => _pendingSyncCount;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetNetworkStatus(bool isOnline)
    {
        _networkStatus = isOnline ? "Online" : "Offline — billing available";
        OnPropertyChanged(nameof(NetworkStatus));
    }

    public void SetBranchServerStatus(bool isOnline)
    {
        _branchServerStatus = isOnline ? "Branch API connected" : "Local branch server starting or offline — billing still works";
        OnPropertyChanged(nameof(BranchServerStatus));
    }

    public void SetCloudServerStatus(bool isOnline)
    {
        _cloudServerStatus = isOnline
            ? "Cloud API connected"
            : "Cloud API starting or offline — sign-in may retry";
        OnPropertyChanged(nameof(CloudServerStatus));
    }

    public void SetCloudSyncStatus(string status, int pendingCount)
    {
        _cloudSyncStatus = status;
        _pendingSyncCount = pendingCount;
        OnPropertyChanged(nameof(CloudSyncStatus));
        OnPropertyChanged(nameof(PendingSyncCount));
    }

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}