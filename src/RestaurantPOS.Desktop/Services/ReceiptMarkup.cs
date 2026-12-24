using System.Text.RegularExpressions;
using RestaurantPOS.Printing.Rendering;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace RestaurantPOS.Desktop.Services;

public static partial class ReceiptMarkup
{
    public static void ApplyToRichTextBox(RichTextBox richTextBox, string markedUpText, int paperWidthMm = 80)
    {
        var document = BuildFlowDocument(markedUpText, paperWidthMm, emphasizeBold: true);
        richTextBox.Document = document;
        var width = ThermalReceiptLayout.PageWidthPixels(paperWidthMm);
        richTextBox.MinWidth = width;
        richTextBox.Width = width;
        ApplyPreviewWatermark(richTextBox, paperWidthMm);
    }

    private static void ApplyPreviewWatermark(RichTextBox richTextBox, int paperWidthMm)
    {
        var logo = ReceiptBranding.TryLoadLogo();
        if (logo is null)
        {
            return;
        }

        var width = ThermalReceiptLayout.PageWidthPixels(paperWidthMm);
        richTextBox.Background = new ImageBrush(logo)
        {
            Stretch = Stretch.Uniform,
            AlignmentX = AlignmentX.Center,
            AlignmentY = AlignmentY.Top,
            Opacity = 0.1,
            Viewport = new Rect(0, 4, width, width * 0.45),
            ViewportUnits = BrushMappingMode.Absolute,
            TileMode = TileMode.None,
        };
    }

    public static FlowDocument BuildFlowDocument(string markedUpText, int paperWidthMm = 80, bool emphasizeBold = true) =>
        BuildDocument(markedUpText, paperWidthMm, emphasizeBold);

    public static FlowDocument BuildFlowDocumentForPrint(string markedUpText, int paperWidthMm)
    {
        var document = BuildDocument(markedUpText, paperWidthMm, emphasizeBold: false);
        document.PagePadding = new Thickness(4, 2, 4, 2);
        return document;
    }

    private static FlowDocument BuildDocument(string markedUpText, int paperWidthMm, bool emphasizeBold)
    {
        var lines = string.IsNullOrEmpty(markedUpText)
            ? []
            : markedUpText.Split(["\r\n", "\n"], StringSplitOptions.None);

        var pageWidth = ThermalReceiptLayout.PageWidthPixels(paperWidthMm);
        var padding = new Thickness(2, 4, 2, 4);
        var columnWidth = Math.Max(32, pageWidth - padding.Left - padding.Right);
        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Consolas, Courier New"),
            FontSize = ThermalReceiptLayout.BodyFontSize,
            PageWidth = pageWidth,
            PageHeight = ThermalReceiptLayout.PageHeightForLineCount(Math.Max(lines.Length, 1)),
            PagePadding = padding,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            TextAlignment = TextAlignment.Left,
            ColumnWidth = columnWidth,
        };

        if (lines.Length == 0)
        {
            return document;
        }

        foreach (var rawLine in lines)
        {
            if (string.Equals(rawLine.Trim(), ThermalEscPosMarkers.PaperCut, StringComparison.Ordinal))
            {
                document.Blocks.Add(new Paragraph(new Run("— paper cut (KOT / bill) —"))
                {
                    Margin = new Thickness(0, 8, 0, 8),
                    TextAlignment = TextAlignment.Center,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x99, 0x99, 0x99)),
                    FontSize = ThermalReceiptLayout.BodyFontSize - 1,
                });
                continue;
            }

            var paragraph = new Paragraph
            {
                Margin = new Thickness(0),
                Padding = new Thickness(0),
                LineHeight = ThermalReceiptLayout.LineHeight,
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
            };

            if (TryAddDimLine(paragraph, rawLine, document.FontFamily))
            {
                document.Blocks.Add(paragraph);
                continue;
            }

            var useBold = emphasizeBold && ShouldEmphasizeLine(rawLine);
            if (useBold)
            {
                foreach (var segment in ParseSegments(rawLine))
                {
                    paragraph.Inlines.Add(new Run(segment.Text)
                    {
                        FontWeight = segment.Bold ? FontWeights.Bold : FontWeights.Normal,
                        FontFamily = document.FontFamily,
                        FontSize = ResolveEmphasisSize(segment.Text, segment.Bold),
                    });
                }
            }
            else
            {
                paragraph.Inlines.Add(new Run(StripBold(rawLine))
                {
                    FontFamily = document.FontFamily,
                    FontSize = ThermalReceiptLayout.BodyFontSize,
                });
            }

            document.Blocks.Add(paragraph);
        }

        return document;
    }

    /// <summary>Bold only on centered headers/footer — keeps column rows monospace-aligned.</summary>
    private static bool ShouldEmphasizeLine(string line)
    {
        var plain = StripBold(line);
        if (string.IsNullOrWhiteSpace(plain))
        {
            return false;
        }

        if (plain.TrimStart() != plain)
        {
            return true;
        }

        if (plain.Contains("Token No.", StringComparison.OrdinalIgnoreCase)
            || plain.Contains("Thanks & Visit", StringComparison.OrdinalIgnoreCase)
            || plain.Contains("Total Qty", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    private static double ResolveEmphasisSize(string text, bool bold)
    {
        if (!bold)
        {
            return ThermalReceiptLayout.BodyFontSize;
        }

        if (text.Contains('₹', StringComparison.Ordinal)
            || text.Contains("Grand Total", StringComparison.OrdinalIgnoreCase))
        {
            return ThermalReceiptLayout.BodyFontSize + 0.5;
        }

        return ThermalReceiptLayout.BodyFontSize + 1.25;
    }

    private static string StripBold(string line) =>
        line.Replace("**", string.Empty, StringComparison.Ordinal);

    private static bool TryAddDimLine(Paragraph paragraph, string rawLine, FontFamily fontFamily)
    {
        var match = DimLineRegex().Match(rawLine);
        if (!match.Success)
        {
            return false;
        }

        paragraph.Inlines.Add(new Run(match.Groups[1].Value)
        {
            FontFamily = fontFamily,
            FontSize = ThermalReceiptLayout.BodyFontSize - 1.75,
            Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88)),
        });
        return true;
    }

    [GeneratedRegex(@"^__(.+?)__$")]
    private static partial Regex DimLineRegex();

    private static IEnumerable<(string Text, bool Bold)> ParseSegments(string line)
    {
        var pattern = BoldSegmentRegex();
        var index = 0;
        foreach (Match match in pattern.Matches(line))
        {
            if (match.Index > index)
            {
                yield return (line[index..match.Index], false);
            }

            yield return (match.Groups[1].Value, true);
            index = match.Index + match.Length;
        }

        if (index < line.Length)
        {
            yield return (line[index..], false);
        }
    }

    [GeneratedRegex(@"\*\*(.+?)\*\*")]
    private static partial Regex BoldSegmentRegex();
}