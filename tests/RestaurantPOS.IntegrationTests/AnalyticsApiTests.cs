using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RestaurantPOS.Contracts.Analytics;
using RestaurantPOS.Contracts.Auth;
using RestaurantPOS.Domain.Constants;
using RestaurantPOS.Domain.Entities.Billing;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Infrastructure.Persistence;
using RestaurantPOS.IntegrationTests.Infrastructure;
using Xunit;

namespace RestaurantPOS.IntegrationTests;

public sealed class AnalyticsApiTests : IClassFixture<BranchApiTestFactory>, IAsyncLifetime
{
    private readonly BranchApiTestFactory _factory;
    private readonly CloudApiTestFactory _cloudFactory = new();

    public AnalyticsApiTests(BranchApiTestFactory factory) => _factory = factory;

    public async Task InitializeAsync() => await _cloudFactory.InitializeAsync().ConfigureAwait(false);

    public async Task DisposeAsync() => await _cloudFactory.DisposeAsync().ConfigureAwait(false);

    [Fact]
    public async Task Analytics_report_returns_dashboard_metrics_for_seeded_bill()
    {
        await _factory.InitializeAsync().ConfigureAwait(false);
        await SeedBillAsync().ConfigureAwait(false);

        var client = _factory.CreateClient();
        var token = await LoginAsync(_cloudFactory.CreateClient()).ConfigureAwait(false);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync(
            "/api/v1/analytics/report",
            new AnalyticsQueryRequest(AnalyticsDatePreset.Today)).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        var report = await response.Content.ReadFromJsonAsync<AnalyticsReportDto>().ConfigureAwait(false);
        Assert.NotNull(report);
        Assert.True(report!.Dashboard.GrossSales >= 100m);
        Assert.NotEmpty(report.Charts);
    }

    [Fact]
    public async Task Analytics_export_csv_returns_file()
    {
        await _factory.InitializeAsync().ConfigureAwait(false);
        await SeedBillAsync().ConfigureAwait(false);

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await LoginAsync(_cloudFactory.CreateClient()));

        var response = await client.PostAsJsonAsync(
            "/api/v1/analytics/export",
            new AnalyticsExportRequest(new AnalyticsQueryRequest(AnalyticsDatePreset.Today), ReportExportFormat.Csv)).ConfigureAwait(false);

        response.EnsureSuccessStatusCode();
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
    }

    private async Task SeedBillAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BranchDbContext>();
        var bill = new Bill
        {
            Id = Guid.NewGuid(),
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            BillNumber = $"AN-{Guid.NewGuid():N}"[..12],
            Subtotal = 100m,
            DiscountTotal = 0m,
            TaxTotal = 5m,
            GrandTotal = 105m,
            IsFinalized = true,
            Status = BillStatus.Finalized,
            FinalizedAtUtc = DateTimeOffset.UtcNow,
        };
        db.Bills.Add(bill);
        db.BillItems.Add(new BillItem
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            BillId = bill.Id,
            ProductId = SeedIds.ProductId,
            Description = "Test",
            Quantity = 1,
            UnitPrice = 100m,
            LineTotal = 100m,
        });
        db.Payments.Add(new Payment
        {
            OrganizationId = SeedIds.OrganizationId,
            BranchId = SeedIds.BranchId,
            BillId = bill.Id,
            Method = PaymentMethod.Cash,
            EntryType = PaymentEntryType.Sale,
            Amount = 105m,
            RecordedAtUtc = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    private static async Task<string> LoginAsync(HttpClient client)
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("admin@demo.local", "Password123!")).ConfigureAwait(false);
        login.EnsureSuccessStatusCode();
        var payload = await login.Content.ReadFromJsonAsync<LoginResponse>().ConfigureAwait(false);
        return payload!.AccessToken;
    }
}