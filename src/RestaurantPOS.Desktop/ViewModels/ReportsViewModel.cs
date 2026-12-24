using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public partial class ReportsViewModel(
    IAnalyticsClient analyticsClient,
    IBranchBillArchiveSyncService branchBillSync,
    ICloudBillSyncService cloudBillSync) : ViewModelBase
{
    private readonly SemaphoreSlim _loadGate = new(1, 1);
    public IReadOnlyList<AnalyticsDatePreset> Presets { get; } = Enum.GetValues<AnalyticsDatePreset>();

    public IReadOnlyList<AnalyticsComparisonMode> Comparisons { get; } = Enum.GetValues<AnalyticsComparisonMode>();

    public IReadOnlyList<ReportExportFormat> ExportFormats { get; } = Enum.GetValues<ReportExportFormat>();

    [ObservableProperty]
    private AnalyticsDatePreset _selectedPreset = AnalyticsDatePreset.Today;

    [ObservableProperty]
    private AnalyticsComparisonMode _selectedComparison = AnalyticsComparisonMode.None;

    [ObservableProperty]
    private ReportExportFormat _selectedExportFormat = ReportExportFormat.Pdf;

    [ObservableProperty]
    private DateTime? _customFrom = DateTime.Today.AddDays(-7);

    [ObservableProperty]
    private DateTime? _customTo = DateTime.Today;

    [ObservableProperty]
    private AnalyticsReportDto? _report;

    [ObservableProperty]
    private string _statusMessage = "Select a range — data refreshes when filters change.";

    [ObservableProperty]
    private bool _isBusy;

    public ObservableCollection<ChartSeriesDto> Charts { get; } = [];

    partial void OnSelectedPresetChanged(AnalyticsDatePreset value) => _ = ReloadForFilterChangeAsync();

    partial void OnSelectedComparisonChanged(AnalyticsComparisonMode value) => _ = ReloadForFilterChangeAsync();

    partial void OnCustomFromChanged(DateTime? value)
    {
        if (SelectedPreset == AnalyticsDatePreset.Custom)
        {
            _ = ReloadForFilterChangeAsync();
        }
    }

    partial void OnCustomToChanged(DateTime? value)
    {
        if (SelectedPreset == AnalyticsDatePreset.Custom)
        {
            _ = ReloadForFilterChangeAsync();
        }
    }

    partial void OnIsBusyChanged(bool value)
    {
        LoadCommand.NotifyCanExecuteChanged();
        ExportCommand.NotifyCanExecuteChanged();
        PrintCommand.NotifyCanExecuteChanged();
    }

    private bool CanRunReport() => !IsBusy;

    private async Task ReloadForFilterChangeAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (SelectedPreset == AnalyticsDatePreset.Custom && (!CustomFrom.HasValue || !CustomTo.HasValue))
        {
            StatusMessage = "Choose custom from and to dates, then wait for refresh.";
            return;
        }

        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand(CanExecute = nameof(CanRunReport))]
    private async Task LoadAsync()
    {
        if (SelectedPreset == AnalyticsDatePreset.Custom && (!CustomFrom.HasValue || !CustomTo.HasValue))
        {
            StatusMessage = "Custom range needs both start and end dates.";
            return;
        }

        await _loadGate.WaitAsync().ConfigureAwait(true);
        IsBusy = true;
        StatusMessage = "Loading analytics…";
        try
        {
            await SyncBillsBeforeReportAsync().ConfigureAwait(true);

            var request = BuildQueryRequest();
            using var reportCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var outcome = await analyticsClient.GetReportAsync(request, reportCts.Token).ConfigureAwait(true);
            if (!outcome.Success || outcome.Data is null)
            {
                Report = null;
                Charts.Clear();
                StatusMessage = outcome.ErrorMessage ?? "Unable to load analytics.";
                return;
            }

            Report = outcome.Data;
            Charts.Clear();
            foreach (var chart in outcome.Data.Charts)
            {
                Charts.Add(chart);
            }

            var comparisonHint = outcome.Data.Comparison is null
                ? string.Empty
                : " · comparison included";
            StatusMessage =
                $"Loaded {outcome.Data.Range.LocalStart:dd MMM} – {outcome.Data.Range.LocalEnd:dd MMM} ({outcome.Data.Range.TimeZoneId}) · local database{comparisonHint}";
        }
        catch (OperationCanceledException)
        {
            Report = null;
            Charts.Clear();
            StatusMessage = "Analytics timed out — tap Refresh.";
        }
        catch (Exception ex)
        {
            Report = null;
            Charts.Clear();
            StatusMessage = $"Analytics error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            _loadGate.Release();
        }
    }

    private async Task SyncBillsBeforeReportAsync()
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            await cloudBillSync.DrainPendingBillsAsync(cts.Token).ConfigureAwait(true);
            await branchBillSync.PushUnsyncedBillsAsync(cts.Token).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Bill sync still running — report uses last Neon snapshot; tap Refresh.";
        }
        catch
        {
            // Report still loads from Neon; local-only bills are merged on the client.
        }
    }

    [RelayCommand(CanExecute = nameof(CanRunReport))]
    private async Task ExportAsync()
    {
        if (Report is null)
        {
            await LoadAsync().ConfigureAwait(true);
            if (Report is null)
            {
                return;
            }
        }

        IsBusy = true;
        try
        {
            var outcome = await analyticsClient.ExportAsync(
                new AnalyticsExportRequest(BuildQueryRequest(), SelectedExportFormat)).ConfigureAwait(true);

            if (!outcome.Success || outcome.Data is null)
            {
                StatusMessage = outcome.ErrorMessage ?? "Export failed.";
                return;
            }

            var result = outcome.Data;
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RestaurantPOS");
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, result.FileName);
            await File.WriteAllBytesAsync(path, result.Content).ConfigureAwait(true);
            StatusMessage = $"Saved {result.FileName} to Documents\\RestaurantPOS";
            _lastExportPath = path;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? _lastExportPath;

    [RelayCommand(CanExecute = nameof(CanRunReport))]
    private async Task PrintAsync()
    {
        await ExportAsync().ConfigureAwait(true);
        if (string.IsNullOrWhiteSpace(_lastExportPath) || !File.Exists(_lastExportPath))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(_lastExportPath) { UseShellExecute = true });
            StatusMessage = "Opened report — use your PDF viewer to print.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Export saved but could not open viewer: {ex.Message}";
        }
    }

    private AnalyticsQueryRequest BuildQueryRequest()
    {
        DateOnly? from = SelectedPreset == AnalyticsDatePreset.Custom && CustomFrom.HasValue
            ? DateOnly.FromDateTime(CustomFrom.Value)
            : null;
        DateOnly? to = SelectedPreset == AnalyticsDatePreset.Custom && CustomTo.HasValue
            ? DateOnly.FromDateTime(CustomTo.Value)
            : null;

        return new AnalyticsQueryRequest(SelectedPreset, from, to, SelectedComparison);
    }
}