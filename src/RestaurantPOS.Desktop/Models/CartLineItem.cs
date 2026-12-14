using CommunityToolkit.Mvvm.ComponentModel;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Desktop.Models;

public sealed partial class CartLineItem : ObservableObject
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public Guid ProductId { get; init; }

    public Guid CategoryId { get; set; }

    public GstProductTaxProfile TaxProfile { get; set; } = SampleGstCatalog.DefaultTaxProfile;

    public string ProductName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    private decimal _unitPrice;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    private decimal _quantity = 1;

    public string? Notes { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}