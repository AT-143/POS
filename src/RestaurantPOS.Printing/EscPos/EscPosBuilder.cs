using System.Text;
using RestaurantPOS.Invoicing.Rendering;

namespace RestaurantPOS.Printing.EscPos;

public sealed class EscPosBuilder
{
    private readonly List<byte> _buffer = [];
    private readonly int _charsPerLine;

    public EscPosBuilder(int paperWidthMm = 80) =>
        _charsPerLine = ThermalPaperLayout.CharsPerLine(paperWidthMm);

    public EscPosBuilder Initialize() { _buffer.AddRange(EscPosCommands.Initialize); return this; }

    public EscPosBuilder TextLine(string? text)
    {
        if (!string.IsNullOrEmpty(text))
        {
            _buffer.AddRange(Encoding.ASCII.GetBytes(text));
        }

        _buffer.Add(EscPosCommands.LineFeed);
        return this;
    }

    public EscPosBuilder Separator(char character = '-')
    {
        _buffer.AddRange(Encoding.UTF8.GetBytes(new string(character, _charsPerLine)));
        _buffer.Add(EscPosCommands.LineFeed);
        return this;
    }

    public EscPosBuilder Center(string text)
    {
        if (text.Length >= _charsPerLine)
        {
            return TextLine(text);
        }

        var pad = (_charsPerLine - text.Length) / 2;
        return TextLine(new string(' ', pad) + text);
    }

    public EscPosBuilder BoldLine(string text)
    {
        _buffer.AddRange(EscPosCommands.BoldOn);
        _buffer.AddRange(Encoding.UTF8.GetBytes(text));
        _buffer.Add(EscPosCommands.LineFeed);
        _buffer.AddRange(EscPosCommands.BoldOff);
        return this;
    }

    public EscPosBuilder BoldCenter(string text)
    {
        var line = text.Length >= _charsPerLine
            ? text
            : new string(' ', (_charsPerLine - text.Length) / 2) + text;

        _buffer.AddRange(EscPosCommands.BoldOn);
        _buffer.AddRange(Encoding.UTF8.GetBytes(line));
        _buffer.Add(EscPosCommands.LineFeed);
        _buffer.AddRange(EscPosCommands.BoldOff);
        return this;
    }

    public EscPosBuilder OpenCashDrawer()
    {
        _buffer.AddRange(EscPosCommands.OpenCashDrawer);
        return this;
    }

    public EscPosBuilder Cut()
    {
        _buffer.AddRange(EscPosCommands.PartialCut);
        return this;
    }

    public EscPosBuilder Feed(int lines = 3)
    {
        for (var i = 0; i < lines; i++)
        {
            _buffer.Add(EscPosCommands.LineFeed);
        }

        return this;
    }

    public byte[] Build()
    {
        Feed(5);
        Cut();
        return _buffer.ToArray();
    }
}