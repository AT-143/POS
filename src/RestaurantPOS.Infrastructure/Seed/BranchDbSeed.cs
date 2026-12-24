using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestaurantPOS.Domain.Constants;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Entities.Catalog;
using RestaurantPOS.Domain.Entities.Operations;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Domain.Entities.Kitchen;
using RestaurantPOS.Domain.Entities.Printing;
using RestaurantPOS.Invoicing.Templates;
using RestaurantPOS.Infrastructure.Persistence;

namespace RestaurantPOS.Infrastructure.Seed;

public static class BranchDbSeed
{
    public static async Task EnsureSchemaAsync(BranchDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (IsSqlite(dbContext))
        {
            await ApplyBranchSqliteSchemaAsync(dbContext, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public static async Task SeedAsync(BranchDbContext dbContext, ILogger logger, CancellationToken cancellationToken = default)
    {
        await EnsureSchemaAsync(dbContext, cancellationToken).ConfigureAwait(false);

        if (await dbContext.TaxClassifications.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        logger.LogInformation("Seeding branch defaults (tax, GST, printers); menu is empty until you add items.");

        var tax = new TaxClassification
        {
            Id = SeedIds.TaxClassificationId,
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Code = "GST5",
            Name = "GST 5%",
            CgstRate = 2.5m,
            SgstRate = 2.5m,
            IgstRate = 5m,
            DefaultHsnSac = "996331",
            SupplyCategory = GstSupplyCategory.Taxable,
            IsInclusive = false,
        };

        var gstSettings = new BranchGstSettings
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            RegistrationStatus = GstRegistrationStatus.Regular,
            Gstin = "27AAAAA0000A1Z5",
            BranchStateCode = "27",
            LegalBusinessName = "Demo Restaurant Pvt Ltd",
            TradeName = "Demo Diner",
            RegisteredAddress = "Mumbai, Maharashtra",
        };

        var templateDefinition = InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.Thermal80);
        templateDefinition.Restaurant.LegalName = gstSettings.LegalBusinessName;
        templateDefinition.Restaurant.Gstin = gstSettings.Gstin;

        var invoiceTemplate = new InvoiceTemplate
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Name = templateDefinition.Name,
            TemplateVersion = 1,
            PaperWidthMm = 80,
            TemplateJson = InvoiceTemplateSerializer.Serialize(templateDefinition),
            IsDefault = true,
        };

        dbContext.BranchReportingSettings.Add(new BranchReportingSettings
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            TimeZoneId = "Asia/Kolkata",
            WeekStartsOn = DayOfWeek.Monday,
        });

        dbContext.TaxClassifications.Add(tax);

        Category? demoCategory = null;
        if (IsSqlite(dbContext))
        {
            demoCategory = new Category
            {
                Id = SeedIds.CategoryId,
                OrganizationId = SeedIds.OrganizationId,
                BranchId = SeedIds.BranchId,
                Name = "Mains",
                SortOrder = 1,
            };

            dbContext.Categories.Add(demoCategory);
            dbContext.Products.Add(new Product
            {
                Id = SeedIds.ProductId,
                OrganizationId = SeedIds.OrganizationId,
                BranchId = SeedIds.BranchId,
                CategoryId = demoCategory.Id,
                TaxClassificationId = tax.Id,
                Name = "Masala Dosa",
                Sku = "DOSA-001",
                HsnSac = "996331",
                BasePrice = 120m,
                DineInBasePrice = 130m,
                TakeawayBasePrice = 120m,
                UnitCost = 45m,
            });
            for (var table = 1; table <= 8; table++)
            {
                dbContext.DiningTables.Add(new DiningTable
                {
                    OrganizationId = SeedIds.OrganizationId,
                    BranchId = SeedIds.BranchId,
                    Name = $"T{table}",
                    Capacity = 4,
                });
            }
        }

        var kitchenPrinterId = Guid.NewGuid();
        var billingPrinterId = Guid.NewGuid();
        var mainKitchenId = Guid.NewGuid();

        var mainKitchen = new KitchenStation
        {
            Id = mainKitchenId,
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Name = "Main Kitchen",
            Code = "MAIN",
            DefaultPrinterId = kitchenPrinterId,
        };

        var barStation = new KitchenStation
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Name = "Bar",
            Code = "BAR",
            DefaultPrinterId = kitchenPrinterId,
        };

        var kitchenPrinter = new Printer
        {
            Id = kitchenPrinterId,
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Name = "Kitchen TCP 80mm",
            ConnectionType = PrinterConnectionType.TcpRaw9100,
            Address = "127.0.0.1:9100",
            PaperWidthMm = 80,
            IsKitchenPrinter = true,
            IsActive = true,
        };

        var billingPrinter = new Printer
        {
            Id = billingPrinterId,
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            Name = "Counter Receipt",
            ConnectionType = PrinterConnectionType.WindowsUsbSpooler,
            Address = "Microsoft Print to PDF",
            PaperWidthMm = 80,
            IsBillingPrinter = true,
            SupportsCashDrawer = true,
            OpenCashDrawerOnReceipt = false,
            IsActive = true,
        };

        kitchenPrinter.KitchenStationId = mainKitchenId;
        if (demoCategory is not null)
        {
            demoCategory.KitchenStationId = mainKitchenId;
        }

        dbContext.BranchGstSettings.Add(gstSettings);
        dbContext.InvoiceTemplates.Add(invoiceTemplate);
        dbContext.KitchenStations.Add(mainKitchen);
        dbContext.KitchenStations.Add(barStation);
        dbContext.Printers.Add(kitchenPrinter);
        dbContext.Printers.Add(billingPrinter);

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task ApplyBranchSqliteSchemaAsync(
        BranchDbContext dbContext,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await dbContext.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
        }

        await BranchSqliteSchemaPatcher.ApplyAsync(dbContext, cancellationToken).ConfigureAwait(false);
    }

    private static bool IsSqlite(DbContext dbContext) =>
        dbContext.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;
}