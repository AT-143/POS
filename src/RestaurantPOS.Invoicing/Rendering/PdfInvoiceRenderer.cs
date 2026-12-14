using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RestaurantPOS.Gst;

namespace RestaurantPOS.Invoicing.Rendering;

public sealed class PdfInvoiceRenderer
{
    static PdfInvoiceRenderer()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Render(InvoiceRenderContext context)
    {
        var display = GstInvoiceDisplayBuilder.Build(
            context.TaxSnapshot,
            context.Template.ToDisplayPreferences());

        var isA4 = context.Template.LayoutKind == Templates.InvoiceLayoutKind.A4;
        var pageSize = isA4 ? PageSizes.A4 : new PageSize(
            context.Template.PaperWidthMm * 2.83465f,
            297 * 2.83465f);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(pageSize);
                page.Margin(
                    (float)context.Template.Margins.TopMm,
                    Unit.Millimetre);

                page.DefaultTextStyle(style => style.FontSize(context.Template.Typography.BodyFontSizePt));

                page.Content().Column(column =>
                {
                    column.Spacing(4);
                    column.Item().AlignCenter().Text(display.Title).FontSize(context.Template.Typography.TitleFontSizePt).Bold();
                    column.Item().AlignCenter().Text(context.Template.Restaurant.LegalName);

                    if (display.ShowGstin && !string.IsNullOrWhiteSpace(display.Gstin))
                    {
                        column.Item().Text($"{display.Labels.Gstin}: {display.Gstin}");
                    }

                    column.Item().Text($"{display.Labels.BillNumber}: {context.BillNumber}");
                    if (!string.IsNullOrWhiteSpace(context.TokenNumber))
                    {
                        column.Item().Text($"{display.Labels.TokenNumber}: {context.TokenNumber}");
                    }

                    column.Item().LineHorizontal(1);

                    foreach (var line in display.Lines)
                    {
                        column.Item().Text(line.ProductName).SemiBold();
                        if (display.ShowHsnColumn && !string.IsNullOrWhiteSpace(line.HsnSac))
                        {
                            column.Item().Text($"{display.Labels.Hsn}: {line.HsnSac}").FontColor(Colors.Grey.Darken2);
                        }

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"{line.Quantity} x {line.UnitPrice:0.00}");
                            row.ConstantItem(80).AlignRight().Text(line.LineTotal.ToString("0.00"));
                        });
                    }

                    column.Item().LineHorizontal(1);
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text(display.Labels.Subtotal);
                        row.ConstantItem(80).AlignRight().Text(display.Subtotal.ToString("0.00"));
                    });

                    if (display.Discount > 0)
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(display.Labels.Discount);
                            row.ConstantItem(80).AlignRight().Text(display.Discount.ToString("0.00"));
                        });
                    }

                    if (display.ShowCgst && display.CgstTotal > 0)
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(display.Labels.Cgst);
                            row.ConstantItem(80).AlignRight().Text(display.CgstTotal.ToString("0.00"));
                        });
                    }

                    if (display.ShowSgst && display.SgstTotal > 0)
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(display.Labels.Sgst);
                            row.ConstantItem(80).AlignRight().Text(display.SgstTotal.ToString("0.00"));
                        });
                    }

                    if (display.ShowIgst && display.IgstTotal > 0)
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(display.Labels.Igst);
                            row.ConstantItem(80).AlignRight().Text(display.IgstTotal.ToString("0.00"));
                        });
                    }

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text(display.Labels.GrandTotal).Bold();
                        row.ConstantItem(80).AlignRight().Text(display.GrandTotal.ToString("0.00")).Bold();
                    });

                    if (!string.IsNullOrWhiteSpace(context.Template.Footer.CustomText))
                    {
                        column.Item().PaddingTop(8).AlignCenter().Text(context.Template.Footer.CustomText);
                    }
                });
            });
        });

        return document.GeneratePdf();
    }
}