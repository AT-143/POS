using System.ComponentModel;

namespace RestaurantPOS.Desktop.Services;

public interface IAppStatusService : INotifyPropertyChanged
{
    string NetworkStatus { get; }

    string BranchServerStatus { get; }

    string CloudServerStatus { get; }

    string CloudSyncStatus { get; }

    int PendingSyncCount { get; }

    void SetNetworkStatus(bool isOnline);

    void SetBranchServerStatus(bool isOnline);

    void SetCloudServerStatus(bool isOnline);

    void SetCloudSyncStatus(string status, int pendingCount);
}