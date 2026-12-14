namespace RestaurantPOS.Desktop.Services;

public sealed class PosSalesModeService : IPosSalesModeService
{
    public PosSalesMode Mode { get; private set; } = PosSalesMode.Takeaway;

    public event EventHandler? ModeChanged;

    public void SetMode(PosSalesMode mode)
    {
        if (Mode == mode)
        {
            return;
        }

        Mode = mode;
        ModeChanged?.Invoke(this, EventArgs.Empty);
    }
}