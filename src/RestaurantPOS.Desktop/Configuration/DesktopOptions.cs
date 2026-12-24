namespace RestaurantPOS.Desktop.Configuration;

public sealed class DesktopOptions
{
    public const string SectionName = "Desktop";

    public string CashierName { get; set; } = "Cashier";

    public string RestaurantDisplayName { get; set; } = "Chittibabu Kodi Pulav";

    public string RestaurantAddress { get; set; } = "Samarlakota, Andhra Pradesh";

    public int BillPaperWidthMm { get; set; } = 80;

    /// <summary>Windows spooler name for ESC/POS thermal (USB). Set to your 58/80mm printer exact name.</summary>
    public string? ThermalPrinterName { get; set; }

    /// <summary>When true, Print sends RAW ESC/POS to ThermalPrinterName instead of Windows graphics.</summary>
    public bool UseEscPosThermalPrint { get; set; } = true;

    public string TerminalName { get; set; } = "Terminal";

    public bool UseSampleCatalog { get; set; }

    /// <summary>Menu and finalized bills use Cloud API (Neon Postgres) instead of local SQLite catalog.</summary>
    public bool UseCloudMenuAndBills { get; set; } = true;

    /// <summary>
    /// When true, the embedded Cloud API uses SQLite under %LocalAppData%\RestaurantPOS\servers\cloud.db
    /// (offline demo installer). When false, Cloud API uses Neon Postgres from <c>.env.local</c>.
    /// </summary>
    public bool EmbeddedCloudUsesSqlite { get; set; }

    /// <summary>
    /// When true, the desktop app starts branch and cloud API processes in the background (no console windows).
    /// Requires API executables under servers\branch and servers\cloud next to the desktop exe (see publish-desktop-bundle.ps1).
    /// if they are not already running. Requires API executables beside the desktop install or under servers/.
    /// </summary>
    public bool AutoStartEmbeddedServers { get; set; } = true;

    public string BranchApiBaseUrl { get; set; } = "http://localhost:5030";

    public string CloudApiBaseUrl { get; set; } = "http://localhost:5031";

    public string BillNumberPrefix { get; set; } = "BL";

    public string TokenNumberPrefix { get; set; } = "T";

    public string GstRegistrationStatus { get; set; } = "Regular";

    /// <summary>Default for the counter GST toggle when no saved preference exists.</summary>
    public bool GstEnabledByDefault { get; set; } = true;

    public string? Gstin { get; set; } = "37MNPK0223JIZI";

    public string BranchStateCode { get; set; } = "27";

    public string PlaceOfSupplyStateCode { get; set; } = "27";

    public bool DiscountAllocatesBeforeTax { get; set; } = true;

    /// <summary>Cashier POS hides admin screens; use Admin Portal for printers, GST, updates, etc.</summary>
    public bool EnableAdminNavigation { get; set; }

    public bool DemoAutoSignIn { get; set; }

    public string DemoLoginEmail { get; set; } = string.Empty;

    public string DemoLoginPassword { get; set; } = string.Empty;

    /// <summary>Auto cloud/Neon sync (no cashier login). Filled from <c>RESTAURANTPOS_SEED_ADMIN_*</c> in <c>.env.local</c>.</summary>
    public string CloudSyncEmail { get; set; } = string.Empty;

    public string CloudSyncPassword { get; set; } = string.Empty;
}