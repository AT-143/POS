namespace RestaurantPOS.Desktop.Services;

public interface IPosSalesModeService
{
    PosSalesMode Mode { get; }

    event EventHandler? ModeChanged;

    void SetMode(PosSalesMode mode);
}