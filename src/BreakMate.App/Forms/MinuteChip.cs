using System.Drawing.Drawing2D;

namespace BreakMate.App.Forms;

/// <summary>
/// A small rounded tag showing a reminder minute with a "✕" to remove it. Raises
/// <see cref="Removed"/> with its minute value when the ✕ is clicked.
/// </summary>
internal sealed class MinuteChip : Control
{
    private const int LeftPad = 12;
    private const int Gap = 8;
    private const int CloseSize = 16;
    private const int RightPad = 12;

    private static readonly Color ChipColor = Color.FromArgb(0xEC, 0xF1, 0xF4);
    private static readonly Color BorderColor = Color.FromArgb(0xD0, 0xD7, 0xDC);
    private static readonly Color TextColor = Color.FromArgb(0x33, 0x3B, 0x41);
    private static readonly Color CloseColor = Color.FromArgb(0x6B, 0x74, 0x7B);
    private static readonly Color CloseHoverColor = Color.FromArgb(0xC0, 0x39, 0x2B);

    private readonly int _minute;
    private readonly int _textWidth;
    private Rectangle _closeBounds;
    private bool _closeHot;

    public MinuteChip(int minute, Font font)
    {
        _minute = minute;
        Font = font;
        Height = 28;
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;

        _textWidth = TextRenderer.MeasureText(minute.ToString(), Font).Width;
        Width = LeftPad + _textWidth + Gap + CloseSize + RightPad;
    }

    /// <summary>Raised with the chip's minute value when its ✕ is clicked.</summary>
    public event Action<int>? Removed;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = RoundedRect(rect, Height / 2))
        {
            using var fill = new SolidBrush(ChipColor);
            using var border = new Pen(BorderColor);
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        TextRenderer.DrawText(
            g,
            _minute.ToString(),
            Font,
            new Rectangle(LeftPad, 0, _textWidth, Height),
            TextColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        _closeBounds = new Rectangle(LeftPad + _textWidth + Gap, (Height - CloseSize) / 2, CloseSize, CloseSize);
        // Draw the "✕" as two strokes so it always renders fully (a font glyph gets clipped).
        const int inset = 4;
        using var pen = new Pen(_closeHot ? CloseHoverColor : CloseColor, 1.6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        g.DrawLine(pen, _closeBounds.Left + inset, _closeBounds.Top + inset, _closeBounds.Right - inset, _closeBounds.Bottom - inset);
        g.DrawLine(pen, _closeBounds.Right - inset, _closeBounds.Top + inset, _closeBounds.Left + inset, _closeBounds.Bottom - inset);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var hot = _closeBounds.Contains(e.Location);
        Cursor = hot ? Cursors.Hand : Cursors.Default;
        if (hot != _closeHot)
        {
            _closeHot = hot;
            Invalidate();
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_closeBounds.Contains(e.Location))
        {
            Removed?.Invoke(_minute);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle rect, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
