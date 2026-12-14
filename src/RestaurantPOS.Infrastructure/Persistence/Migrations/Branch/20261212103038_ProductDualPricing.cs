using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantPOS.Infrastructure.Persistence.Migrations.Branch
{
    /// <inheritdoc />
    public partial class ProductDualPricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultHsnSac",
                table: "TaxClassifications",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegalClassificationLocked",
                table: "TaxClassifications",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SupplyCategory",
                table: "TaxClassifications",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DineInBasePrice",
                table: "Products",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TakeawayBasePrice",
                table: "Products",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitCost",
                table: "Products",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            if (migrationBuilder.ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                migrationBuilder.Sql("""
                    ALTER TABLE "Printers" ALTER COLUMN "ConnectionType" TYPE integer USING (
                        CASE "ConnectionType"
                            WHEN 'WindowsUsbSpooler' THEN 0
                            WHEN 'WindowsLanSpooler' THEN 1
                            WHEN 'TcpRaw9100' THEN 2
                            WHEN 'AndroidBluetooth' THEN 3
                            WHEN 'AndroidLan' THEN 4
                            ELSE 0
                        END);
                    """);
            }
            else
            {
                migrationBuilder.AlterColumn<int>(
                    name: "ConnectionType",
                    table: "Printers",
                    type: "integer",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "character varying(50)",
                    oldMaxLength: 50);
            }

            migrationBuilder.AddColumn<Guid>(
                name: "KitchenStationId",
                table: "Printers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastStatus",
                table: "Printers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastStatusAtUtc",
                table: "Printers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OpenCashDrawerOnReceipt",
                table: "Printers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsCashDrawer",
                table: "Printers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EntryType",
                table: "Payments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RecordedAtUtc",
                table: "Payments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "KotTickets",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsIncremental",
                table: "KotTickets",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "KitchenStationId",
                table: "KotTickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PrintedAtUtc",
                table: "KotTickets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PrinterId",
                table: "KotTickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "KotTickets",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "KotTicketItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCancelled",
                table: "KotTicketItems",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIncremental",
                table: "KotTicketItems",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "KotTicketItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "KitchenStationId",
                table: "Categories",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PrinterId",
                table: "Categories",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CashierUserId",
                table: "Bills",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceTemplateSnapshotJson",
                table: "Bills",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "InvoiceTemplateVersion",
                table: "Bills",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RefundTotal",
                table: "Bills",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Bills",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductVariantId",
                table: "BillItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BranchGstSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RegistrationStatus = table.Column<int>(type: "integer", nullable: false),
                    Gstin = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    TaxRegime = table.Column<int>(type: "integer", nullable: false),
                    BranchStateCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    DiscountAllocatesBeforeTax = table.Column<bool>(type: "boolean", nullable: false),
                    DefaultDocumentType = table.Column<int>(type: "integer", nullable: false),
                    LegalBusinessName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    TradeName = table.Column<string>(type: "text", nullable: true),
                    RegisteredAddress = table.Column<string>(type: "text", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchGstSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BranchReportingSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TimeZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    WeekStartsOn = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchReportingSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ExpenseDateUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceTemplateAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InvoiceTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderType = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceTemplateAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceTemplateAssignments_InvoiceTemplates_InvoiceTemplate~",
                        column: x => x.InvoiceTemplateId,
                        principalTable: "InvoiceTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KitchenStations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DefaultPrinterId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DefaultPrinterId1 = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitchenStations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KitchenStations_Printers_DefaultPrinterId1",
                        column: x => x.DefaultPrinterId1,
                        principalTable: "Printers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PrintJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PrinterId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PayloadJson = table.Column<string>(type: "text", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    MaxAttempts = table.Column<int>(type: "integer", nullable: false),
                    LastError = table.Column<string>(type: "text", nullable: true),
                    StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    KotTicketId = table.Column<Guid>(type: "uuid", nullable: true),
                    BillId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    SyncStatus = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrintJobs_Printers_PrinterId",
                        column: x => x.PrinterId,
                        principalTable: "Printers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BranchGstSettings_BranchId",
                table: "BranchGstSettings",
                column: "BranchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BranchGstSettings_OrganizationId",
                table: "BranchGstSettings",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchGstSettings_OrganizationId_BranchId",
                table: "BranchGstSettings",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_BranchReportingSettings_BranchId",
                table: "BranchReportingSettings",
                column: "BranchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BranchReportingSettings_OrganizationId",
                table: "BranchReportingSettings",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchReportingSettings_OrganizationId_BranchId",
                table: "BranchReportingSettings",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_OrganizationId",
                table: "Expenses",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_OrganizationId_BranchId",
                table: "Expenses",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTemplateAssignments_BranchId_OrderType_IsActive",
                table: "InvoiceTemplateAssignments",
                columns: new[] { "BranchId", "OrderType", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTemplateAssignments_InvoiceTemplateId",
                table: "InvoiceTemplateAssignments",
                column: "InvoiceTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTemplateAssignments_OrganizationId",
                table: "InvoiceTemplateAssignments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTemplateAssignments_OrganizationId_BranchId",
                table: "InvoiceTemplateAssignments",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_KitchenStations_BranchId_Code",
                table: "KitchenStations",
                columns: new[] { "BranchId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KitchenStations_DefaultPrinterId1",
                table: "KitchenStations",
                column: "DefaultPrinterId1");

            migrationBuilder.CreateIndex(
                name: "IX_KitchenStations_OrganizationId",
                table: "KitchenStations",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_KitchenStations_OrganizationId_BranchId",
                table: "KitchenStations",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_PrintJobs_BranchId_IdempotencyKey",
                table: "PrintJobs",
                columns: new[] { "BranchId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrintJobs_BranchId_Status_CreatedAtUtc",
                table: "PrintJobs",
                columns: new[] { "BranchId", "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PrintJobs_OrganizationId",
                table: "PrintJobs",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PrintJobs_OrganizationId_BranchId",
                table: "PrintJobs",
                columns: new[] { "OrganizationId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_PrintJobs_PrinterId",
                table: "PrintJobs",
                column: "PrinterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchGstSettings");

            migrationBuilder.DropTable(
                name: "BranchReportingSettings");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "InvoiceTemplateAssignments");

            migrationBuilder.DropTable(
                name: "KitchenStations");

            migrationBuilder.DropTable(
                name: "PrintJobs");

            migrationBuilder.DropColumn(
                name: "DefaultHsnSac",
                table: "TaxClassifications");

            migrationBuilder.DropColumn(
                name: "IsLegalClassificationLocked",
                table: "TaxClassifications");

            migrationBuilder.DropColumn(
                name: "SupplyCategory",
                table: "TaxClassifications");

            migrationBuilder.DropColumn(
                name: "DineInBasePrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "TakeawayBasePrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "UnitCost",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "KitchenStationId",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "LastStatus",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "LastStatusAtUtc",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "OpenCashDrawerOnReceipt",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "SupportsCashDrawer",
                table: "Printers");

            migrationBuilder.DropColumn(
                name: "EntryType",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RecordedAtUtc",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "IsIncremental",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "KitchenStationId",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "PrintedAtUtc",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "PrinterId",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "KotTickets");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "KotTicketItems");

            migrationBuilder.DropColumn(
                name: "IsCancelled",
                table: "KotTicketItems");

            migrationBuilder.DropColumn(
                name: "IsIncremental",
                table: "KotTicketItems");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "KotTicketItems");

            migrationBuilder.DropColumn(
                name: "KitchenStationId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "PrinterId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CashierUserId",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "InvoiceTemplateSnapshotJson",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "InvoiceTemplateVersion",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "RefundTotal",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "ProductVariantId",
                table: "BillItems");

            migrationBuilder.AlterColumn<string>(
                name: "ConnectionType",
                table: "Printers",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
