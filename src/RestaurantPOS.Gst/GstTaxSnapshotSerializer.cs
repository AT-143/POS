using System.Text.Json;
using RestaurantPOS.Gst.Models;

namespace RestaurantPOS.Gst;

public static class GstTaxSnapshotSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false,
    };

    public static string Serialize(GstTaxSnapshot snapshot) =>
        JsonSerializer.Serialize(snapshot, Options);

    public static GstTaxSnapshot? Deserialize(string json) =>
        JsonSerializer.Deserialize<GstTaxSnapshot>(json, Options);
}