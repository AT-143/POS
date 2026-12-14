using RestaurantPOS.Domain.Common;

namespace RestaurantPOS.Domain.Entities.Billing;

public sealed class BranchReportingSettings : BranchScopedEntity
{
    public string TimeZoneId { get; set; } = "Asia/Kolkata";

    public DayOfWeek WeekStartsOn { get; set; } = DayOfWeek.Monday;
}