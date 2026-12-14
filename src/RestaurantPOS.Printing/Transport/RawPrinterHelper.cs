using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace RestaurantPOS.Printing.Transport;

[SupportedOSPlatform("windows")]
internal static class RawPrinterHelper
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DOC_INFO_1
    {
        public string pDocName;
        public string? pOutputFile;
        public string pDataType;
    }

    [DllImport("winspool.Drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string? printerName, out IntPtr handle, IntPtr defaults);

    [DllImport("winspool.Drv", EntryPoint = "ClosePrinter")]
    private static extern bool ClosePrinter(IntPtr handle);

    [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool StartDocPrinter(IntPtr handle, int level, [In] ref DOC_INFO_1 di);

    [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter")]
    private static extern bool EndDocPrinter(IntPtr handle);

    [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter")]
    private static extern bool StartPagePrinter(IntPtr handle);

    [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter")]
    private static extern bool EndPagePrinter(IntPtr handle);

    [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr handle, byte[] data, int count, out int written);

    public static void SendBytesToPrinter(string printerName, byte[] bytes)
    {
        if (!OpenPrinter(printerName, out var handle, IntPtr.Zero))
        {
            throw new InvalidOperationException($"OpenPrinter failed for '{printerName}'.");
        }

        try
        {
            var docInfo = new DOC_INFO_1
            {
                pDocName = "RestaurantPOS",
                pDataType = "RAW",
            };

            if (!StartDocPrinter(handle, 1, ref docInfo))
            {
                throw new InvalidOperationException("StartDocPrinter failed.");
            }

            try
            {
                if (!StartPagePrinter(handle))
                {
                    throw new InvalidOperationException("StartPagePrinter failed.");
                }

                try
                {
                    if (!WritePrinter(handle, bytes, bytes.Length, out _))
                    {
                        throw new InvalidOperationException("WritePrinter failed.");
                    }
                }
                finally
                {
                    EndPagePrinter(handle);
                }
            }
            finally
            {
                EndDocPrinter(handle);
            }
        }
        finally
        {
            ClosePrinter(handle);
        }
    }
}