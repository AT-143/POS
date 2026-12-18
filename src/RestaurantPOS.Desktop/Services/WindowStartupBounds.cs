using System.Windows;

namespace RestaurantPOS.Desktop.Services;

/// <summary>Size and position the main window so title-bar controls stay on screen (counter PCs vary in resolution/DPI).</summary>
public static class WindowStartupBounds
{
    private const double PreferredWidth = 1280;
    private const double PreferredHeight = 800;
    private const double AbsoluteMinWidth = 800;
    private const double AbsoluteMinHeight = 540;
    private const double WorkAreaMargin = 12;

    public static void Apply(Window window)
    {
        var work = SystemParameters.WorkArea;
        var maxWidth = Math.Max(320, work.Width - WorkAreaMargin * 2);
        var maxHeight = Math.Max(240, work.Height - WorkAreaMargin * 2);

        window.MinWidth = Math.Min(AbsoluteMinWidth, maxWidth);
        window.MinHeight = Math.Min(AbsoluteMinHeight, maxHeight);

        window.Width = Math.Min(PreferredWidth, maxWidth);
        window.Height = Math.Min(PreferredHeight, maxHeight);

        window.Left = work.Left + Math.Max(0, (work.Width - window.Width) / 2);
        window.Top = work.Top + Math.Max(0, (work.Height - window.Height) / 2);

        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.WindowState = WindowState.Normal;
    }
}