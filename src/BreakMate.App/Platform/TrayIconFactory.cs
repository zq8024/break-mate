using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace BreakMate.App.Platform;

/// <summary>
/// Renders the tray icons at runtime: a normal (active) icon and a grayed (paused) icon.
/// Rendering on demand keeps them crisp at any DPI instead of shipping fixed-size .ico frames.
/// Created icon handles are tracked and destroyed on <see cref="Dispose"/>.
/// </summary>
internal sealed partial class TrayIconFactory : IDisposable
{
    private static readonly Color ActiveColor = Color.FromArgb(0x2E, 0x86, 0xDE);
    private static readonly Color PausedColor = Color.FromArgb(0x9E, 0x9E, 0x9E);

    private readonly List<IntPtr> _handles = new();

    /// <summary>Renders the active (running) tray icon.</summary>
    public Icon CreateActive(int size = 32) => Create(ActiveColor, size);

    /// <summary>Renders the paused (grayed) tray icon.</summary>
    public Icon CreatePaused(int size = 32) => Create(PausedColor, size);

    private Icon Create(Color color, int size)
    {
        using var bitmap = new Bitmap(size, size);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var margin = size * 0.10f;
            var rect = new RectangleF(margin, margin, size - 2 * margin, size - 2 * margin);

            using var background = new SolidBrush(color);
            g.FillEllipse(background, rect);

            // A simple clock face: two hands pointing at "rest o'clock".
            using var pen = new Pen(Color.White, Math.Max(1f, size / 16f))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
            };
            var center = new PointF(size / 2f, size / 2f);
            g.DrawLine(pen, center, new PointF(center.X, center.Y - size * 0.22f)); // minute hand
            g.DrawLine(pen, center, new PointF(center.X + size * 0.16f, center.Y)); // hour hand
        }

        var handle = bitmap.GetHicon();
        _handles.Add(handle);
        // Clone into a managed Icon so the returned instance owns its own copy; the raw handle
        // is destroyed on dispose.
        using var fromHandle = Icon.FromHandle(handle);
        return (Icon)fromHandle.Clone();
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
        {
            DestroyIcon(handle);
        }

        _handles.Clear();
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyIcon(IntPtr handle);
}
