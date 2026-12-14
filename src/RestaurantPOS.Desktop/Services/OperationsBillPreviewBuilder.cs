using System.Text.Json;
using RestaurantPOS.Desktop.Models;

namespace RestaurantPOS.Desktop.Services;

public interface IOperationsBillPreviewBuilder
{
    string? TryBuild(DemoBillSummary bill, bool showGstBreakdown);
}

public sealed class OperationsBillPreviewBuilder(
    IGstBillComposer gstBillComposer,
    IBillPreviewService billPreview) : IOperationsBillPreviewBuilder
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public string? TryBuild(DemoBillSummary bill, bool showGstBreakdown)
    {
        if (string.IsNullOrWhiteSpace(bill.ReplayJson))
        {
            return null;
        }

        DemoBillReplayData? replay;
        try
        {
            replay = JsonSerializer.Deserialize<DemoBillReplayData>(bill.ReplayJson, JsonOptions);
        }
        catch
        {
            return null;
        }

        if (replay is null || replay.Lines.Count == 0)
        {
            return null;
        }

        var snapshot = gstBillComposer.Calculate(
            replay.Lines,
            replay.DiscountAmount,
            applyGst: showGstBreakdown,
            forceRegisteredGst: showGstBreakdown);

        return billPreview.BuildInvoicePreview(
            replay.BillNumber,
            replay.TokenNumber,
            replay.CustomerName,
            replay.CashierName,
            replay.OrderType,
            replay.Lines,
            snapshot,
            showGstBreakdown);
    }
}