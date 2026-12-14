using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RestaurantPOS.Desktop.Services;

public static class ReceiptBranding
{
    public const string LogoPackUri = "pack://application:,,,/Assets/Branding/chittibabu-logo.jpg";

    public static ImageSource? TryLoadLogo()
    {
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(LogoPackUri, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch
        {
            return null;
        }
    }
}