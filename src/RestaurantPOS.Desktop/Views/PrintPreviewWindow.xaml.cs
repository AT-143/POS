using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Desktop.Services;

namespace RestaurantPOS.Desktop.Views;

public partial class PrintPreviewWindow : Window
{
    private readonly string _printJobTitle;
    private readonly string _markedUpBody;
    private readonly int _paperWidthMm;
    private readonly IThermalReceiptPrintService _thermalPrint;
    private readonly IDesktopLocalSettingsStore _localSettings;

    public PrintPreviewWindow(
        string title,
        string body,
        int paperWidthMm,
        IThermalReceiptPrintService thermalPrint,
        IDesktopLocalSettingsStore localSettings)
    {
        _paperWidthMm = paperWidthMm;
        _thermalPrint = thermalPrint;
        _localSettings = localSettings;
        InitializeComponent();
        _printJobTitle = title;
        _markedUpBody = body;
        Title = $"{title} — preview";
        HeaderText.Text = title;
        ReceiptMarkup.ApplyToRichTextBox(PreviewBody, body, paperWidthMm);
        StatusText.Text = BuildInitialStatus();
    }

    public static void ShowModal(string title, string body, int paperWidthMm = 80)
    {
        var services = App.Services
            ?? throw new InvalidOperationException("Application host is not ready.");

        var window = new PrintPreviewWindow(
            title,
            body,
            paperWidthMm,
            services.GetRequiredService<IThermalReceiptPrintService>(),
            services.GetRequiredService<IDesktopLocalSettingsStore>())
        {
            Owner = System.Windows.Application.Current?.MainWindow,
        };
        window.ShowDialog();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    private void OnPrintClick(object sender, RoutedEventArgs e)
    {
        var coordinator = new ReceiptPrintService(_thermalPrint, _localSettings);
        if (coordinator.TryDirectThermalPrint(_markedUpBody, _paperWidthMm, out _, out var thermalMessage))
        {
            StatusText.Text = thermalMessage;
            return;
        }

        PrintViaWindowsDialog();
    }

    private void PrintViaWindowsDialog()
    {
        var document = ReceiptMarkup.BuildFlowDocumentForPrint(_markedUpBody, _paperWidthMm);
        var thermalWidth = ThermalReceiptLayout.PageWidthPixels(_paperWidthMm);
        document.PageWidth = thermalWidth;
        document.ColumnWidth = thermalWidth - 6;

        var lineCount = _markedUpBody.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries).Length;
        document.PageHeight = ThermalReceiptLayout.PageHeightForLineCount(lineCount);

        var dialog = new PrintDialog();
        if (dialog.ShowDialog() != true)
        {
            StatusText.Text = "Print cancelled.";
            return;
        }

        var paginator = ((IDocumentPaginatorSource)document).DocumentPaginator;
        paginator.PageSize = new Size(thermalWidth, document.PageHeight);
        dialog.PrintDocument(paginator, _printJobTitle);
        StatusText.Text = "Sent to printer.";
    }

    private string BuildInitialStatus()
    {
        var settings = _localSettings.Current;
        if (!settings.UseEscPosThermalPrint)
        {
            return "Print opens Windows printer dialog (PDF or any printer). Set TVS under Receipt printer for direct thermal.";
        }

        var installed = _thermalPrint.ListInstalledPrinters();
        var printerName = ThermalPrinterDiscovery.ResolveReceiptPrinterName(settings.ThermalPrinterName, installed);
        if (!string.IsNullOrWhiteSpace(printerName))
        {
            return $"Print sends to {printerName}. If that fails, the Windows print dialog opens.";
        }

        return "TVS not connected — Print uses Windows dialog (e.g. Microsoft Print to PDF).";
    }
}