using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.ViewModels;

public partial class ReportsViewModel(IAnalyticsClient analyticsClient) : ViewModelBase
{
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
    private string _statusMessage = "Select a range and refresh from the branch server.";

    public ObservableCollection<ChartSeriesDto> Charts { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        DateOnly? from = SelectedPreset == AnalyticsDatePreset.Custom && CustomFrom.HasValue
            ? DateOnly.FromDateTime(CustomFrom.Value)
            : null;
        DateOnly? to = SelectedPreset == AnalyticsDatePreset.Custom && CustomTo.HasValue
            ? DateOnly.FromDateTime(CustomTo.Value)
            : null;

        var request = new AnalyticsQueryRequest(SelectedPreset, from, to, SelectedComparison);
        Report = await analyticsClient.GetReportAsync(request).ConfigureAwait(true);
        Charts.Clear();
        if (Report is null)
        {
            StatusMessage = "Unable to load analytics (branch API offline or not signed in).";
            return;
        }

        foreach (var chart in Report.Charts)
        {
            Charts.Add(chart);
        }

        StatusMessage = $"Loaded {Report.Range.LocalStart:dd MMM} – {Report.Range.LocalEnd:dd MMM} ({Report.Range.TimeZoneId})";
    }

    [RelayCommand]
    private async Task ExportAsync()
    {
        DateOnly? from = SelectedPreset == AnalyticsDatePreset.Custom && CustomFrom.HasValue
            ? DateOnly.FromDateTime(CustomFrom.Value)
            : null;
        DateOnly? to = SelectedPreset == AnalyticsDatePreset.Custom && CustomTo.HasValue
            ? DateOnly.FromDateTime(CustomTo.Value)
            : null;

        var result = await analyticsClient.ExportAsync(
            new AnalyticsExportRequest(
                new AnalyticsQueryRequest(SelectedPreset, from, to, SelectedComparison),
                SelectedExportFormat)).ConfigureAwait(true);

        if (result is null)
        {
            StatusMessage = "Export failed.";
            return;
        }

        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RestaurantPOS", result.FileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllBytesAsync(path, result.Content).ConfigureAwait(true);
        StatusMessage = $"Exported {result.FileName}";
    }

    [RelayCommand]
    private async Task PrintAsync()
    {
        await ExportAsync().ConfigureAwait(true);
        StatusMessage += " — open the PDF for printing.";
    }
}