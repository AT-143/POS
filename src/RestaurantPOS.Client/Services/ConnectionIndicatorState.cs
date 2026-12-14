namespace RestaurantPOS.Client.Services;

public enum ConnectionIndicatorState
{
  BranchDisconnected,
  BranchConnected,
  CloudSyncPending,
  FullySynchronized,
}