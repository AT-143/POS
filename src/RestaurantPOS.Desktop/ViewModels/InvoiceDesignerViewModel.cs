using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using RestaurantPOS.Desktop.Configuration;
using RestaurantPOS.Gst;
using RestaurantPOS.Gst.Models;
using RestaurantPOS.Invoicing.Rendering;
using RestaurantPOS.Invoicing.Templates;

namespace RestaurantPOS.Desktop.ViewModels;

public sealed partial class InvoiceDesignerViewModel : ViewModelBase
{
    private readonly DesktopOptions _options;

    public InvoiceDesignerViewModel(IOptions<DesktopOptions> options)
    {
        _options = options.Value;
        Template = InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.Thermal80);
        Template.Restaurant.LegalName = _options.RestaurantDisplayName;
        Template.Restaurant.Address = _options.RestaurantAddress;
        Template.Restaurant.Gstin = _options.Gstin;
        Template.Footer.CustomText = "Thanks & Visit Again";
        RefreshPreview();
    }

    [ObservableProperty]
    private InvoiceTemplateDefinition _template;

    [ObservableProperty]
    private string _previewText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Edit template and preview updates live.";

    [ObservableProperty]
    private int _selectedPaperWidth = 80;

    partial void OnSelectedPaperWidthChanged(int value)
    {
        Template.LayoutKind = value switch
        {
            <= 58 => InvoiceLayoutKind.Thermal58,
            >= 200 => InvoiceLayoutKind.A4,
            _ => InvoiceLayoutKind.Thermal80,
        };
        Template.PaperWidthMm = value;
        RefreshPreview();
    }

    partial void OnTemplateChanged(InvoiceTemplateDefinition value) => RefreshPreview();

    [RelayCommand]
    private void SetLayout(string width)
    {
        if (int.TryParse(width, out var paperWidth))
        {
            SelectedPaperWidth = paperWidth;
        }
    }

    [RelayCommand]
    private void ToggleField(string field)
    {
        switch (field)
        {
            case "hsn":
                Template.Fields.ShowHsnSac = !Template.Fields.ShowHsnSac;
                break;
            case "tax":
                Template.Fields.ShowTaxBreakup = !Template.Fields.ShowTaxBreakup;
                break;
            case "qr":
                Template.Fields.ShowQrCode = !Template.Fields.ShowQrCode;
                break;
        }

        OnPropertyChanged(nameof(Template));
        RefreshPreview();
    }

    [RelayCommand]
    private void SaveTemplate()
    {
        Template.TemplateVersion += 1;
        StatusMessage = $"Saved {Template.Name} v{Template.TemplateVersion} (versioned configuration).";
    }

    private void RefreshPreview()
    {
        var snapshot = IndianGstCalculator.Calculate(new GstBillCalculationRequest
        {
            Business = new GstBusinessSettings
            {
                RegistrationStatus = GstRegistrationStatus.Regular,
                Gstin = _options.Gstin,
                BranchStateCode = _options.BranchStateCode,
            },
            PlaceOfSupplyStateCode = _options.PlaceOfSupplyStateCode,
            Lines =
            [
                new GstBillLineInput
                {
                    ProductName = "Masala Dosa",
                    Quantity = 1,
                    UnitPrice = 120,
                    TaxProfile = new GstProductTaxProfile
                    {
                        ClassificationCode = "GST5",
                        HsnSac = "996331",
                        CgstRate = 2.5m,
                        SgstRate = 2.5m,
                        IgstRate = 5m,
                    },
                },
            ],
        });

        PreviewText = InvoicePreviewBuilder.BuildPreviewText(new InvoiceRenderContext
        {
            BillNumber = "BL-2",
            TokenNumber = "T002",
            OrderType = "DineIn",
            CashierName = _options.CashierName,
            Template = Template,
            TaxSnapshot = snapshot,
        });
    }
}