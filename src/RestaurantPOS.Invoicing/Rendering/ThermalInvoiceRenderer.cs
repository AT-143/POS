using System.Text;

namespace RestaurantPOS.Invoicing.Rendering;

public sealed class ThermalInvoiceRenderer
{
    public byte[] RenderEscPos(InvoiceRenderContext context)
    {
        var text = InvoicePreviewBuilder.BuildPreviewText(context);
        var lines = text.Split(Environment.NewLine);
        var builder = new StringBuilder();
        builder.Append((char)27).Append('@');
        foreach (var line in lines)
        {
            builder.AppendLine(line);
        }

        builder.AppendLine();
        builder.AppendLine();
        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    public string RenderPlainText(InvoiceRenderContext context) =>
        InvoicePreviewBuilder.BuildPreviewText(context);
}