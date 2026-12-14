namespace RestaurantPOS.Domain.Enums;

public enum PrinterConnectionType
{
    WindowsUsbSpooler = 0,
    WindowsLanSpooler = 1,
    TcpRaw9100 = 2,
    AndroidBluetooth = 3,
    AndroidLan = 4,
}