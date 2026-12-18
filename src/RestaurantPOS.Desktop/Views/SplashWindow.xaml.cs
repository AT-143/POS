using System.Windows;
using System.Windows.Threading;

namespace RestaurantPOS.Desktop.Views;

public partial class SplashWindow : Window
{
    public SplashWindow() => InitializeComponent();

    public void SetStatus(string message)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Invoke(() => SetStatus(message), DispatcherPriority.Normal);
            return;
        }

        StatusText.Text = string.IsNullOrWhiteSpace(message) ? "Starting application…" : message.Trim();
    }
}