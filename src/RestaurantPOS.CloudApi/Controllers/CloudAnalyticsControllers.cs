using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPOS.Application.Abstractions;
using RestaurantPOS.Application.Authorization;
using RestaurantPOS.Contracts.Analytics;

namespace RestaurantPOS.CloudApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/analytics")]
public sealed class CloudAnalyticsController(IAnalyticsService analyticsService, IAnalyticsExportService exportService) : ControllerBase
{
    [HttpPost("report")]
    [Authorize(Policy = PermissionPolicies.ReportsRead)]
    public async Task<ActionResult<AnalyticsReportDto>> GetReport(
        [FromBody] AnalyticsQueryRequest request,
        CancellationToken cancellationToken) =>
        Ok(await analyticsService.GetReportAsync(request, cancellationToken).ConfigureAwait(false));

    [HttpGet("dashboard")]
    [Authorize(Policy = PermissionPolicies.ReportsRead)]
    public async Task<ActionResult<DashboardMetricsDto>> GetDashboard(
        [FromQuery] AnalyticsDatePreset preset = AnalyticsDatePreset.Today,
        [FromQuery] AnalyticsComparisonMode comparison = AnalyticsComparisonMode.None,
        CancellationToken cancellationToken = default)
    {
        var report = await analyticsService
            .GetReportAsync(new AnalyticsQueryRequest(preset, Comparison: comparison), cancellationToken)
            .ConfigureAwait(false);
        return Ok(report.Dashboard);
    }

    [HttpPost("export")]
    [Authorize(Policy = PermissionPolicies.ReportsRead)]
    public async Task<IActionResult> Export(
        [FromBody] AnalyticsExportRequest request,
        CancellationToken cancellationToken)
    {
        var file = await exportService.ExportAsync(request, cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }
}