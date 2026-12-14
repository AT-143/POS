using System.Text.Json;

namespace RestaurantPOS.Invoicing.Templates;

public static class InvoiceTemplateSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    public static string Serialize(InvoiceTemplateDefinition template) =>
        JsonSerializer.Serialize(template, Options);

    public static InvoiceTemplateDefinition Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.Thermal80);
        }

        return JsonSerializer.Deserialize<InvoiceTemplateDefinition>(json, Options)
            ?? InvoiceTemplateDefinition.CreateDefault(InvoiceLayoutKind.Thermal80);
    }
}