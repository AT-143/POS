namespace RestaurantPOS.Printing.EscPos;

internal static class EscPosCommands
{
    public static byte LineFeed => 0x0A;

    public static byte[] Initialize => [0x1B, 0x40];

    public static byte[] BoldOn => [0x1B, 0x45, 0x01];

    public static byte[] BoldOff => [0x1B, 0x45, 0x00];

    public static byte[] PartialCut => [0x1D, 0x56, 0x01];

    public static byte[] OpenCashDrawer => [0x1B, 0x70, 0x00, 0x19, 0xFA];
}