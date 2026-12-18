using System.Windows;
using Microsoft.Win32;

namespace RestaurantPOS.Desktop.Views;

public partial class MenuExcelImportWindow : Window
{
    public MenuExcelImportWindow()
    {
        InitializeComponent();
    }

    public string? SelectedFilePath { get; private set; }

    private void OnBrowseClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Excel workbook (*.xlsx)|*.xlsx",
            Title = "Select menu Excel file",
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        SelectedFilePath = dialog.FileName;
        FilePathDisplay.Text = SelectedFilePath;
        FilePathDisplay.SetResourceReference(System.Windows.Controls.Control.ForegroundProperty, "TextPrimaryBrush");
        FilePathDisplay.ToolTip = SelectedFilePath;
        ImportButton.IsEnabled = true;
    }

    private void OnImportClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SelectedFilePath))
        {
            return;
        }

        DialogResult = true;
    }
}