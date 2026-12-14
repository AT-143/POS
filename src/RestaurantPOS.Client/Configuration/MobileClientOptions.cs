namespace RestaurantPOS.Client.Configuration;

public sealed class MobileClientOptions
{
    public const string SectionName = "Mobile";

    public string BranchApiBaseUrl { get; set; } = "http://192.168.1.10:5030";

    public string CloudApiBaseUrl { get; set; } = "http://192.168.1.10:5031";

    public bool UseSampleCatalog { get; set; }

    public string BillNumberPrefix { get; set; } = "MB";

    public string TokenNumberPrefix { get; set; } = "T";

    public string GstRegistrationStatus { get; set; } = "Regular";

    public string? Gstin { get; set; } = "27AAAAA0000A1Z5";

    public string BranchStateCode { get; set; } = "27";

    public string PlaceOfSupplyStateCode { get; set; } = "27";

    public bool DiscountAllocatesBeforeTax { get; set; } = true;

    public int BranchPollIntervalSeconds { get; set; } = 8;

    public int ConnectivityPollIntervalSeconds { get; set; } = 5;
}