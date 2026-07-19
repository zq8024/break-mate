using System.ComponentModel;
using System.Drawing.Drawing2D;
using BreakMate.Core.Localization;
using BreakMate.Core.Timing;

namespace BreakMate.App.Forms;

/// <summary>
/// The break reminder: a large, top-most window sized to 80% of the primary monitor and centered
/// on it. It does not lock input — the user can switch away. It owns its own countdown so a
/// settings change mid-break does not affect the in-progress countdown. Skipping pauses the
/// countdown while confirming.
/// </summary>
internal sealed class ReminderForm : Form
{
    // "Obsidian cyan": a near-black blue-obsidian field with a soft off-white heading and a single
    // cool cyan accent — a HUD at rest. The deepest, lowest-glare field we tried (easiest on the
    // eyes) with an unmistakable premium, future-tech read.
    private static readonly Color BackgroundColor = Color.FromArgb(0x0F, 0x14, 0x1A);
    private static readonly Color TextColor = Color.FromArgb(0xE6, 0xEE, 0xF1);          // heading
    private static readonly Color MutedTextColor = Color.FromArgb(0x6E, 0xB9, 0xBF);     // countdown (cyan)
    private static readonly Color SkipTextColor = Color.FromArgb(0x93, 0xCF, 0xD3);      // skip label (brighter cyan)
    private static readonly Color HoverColor = Color.FromArgb(0x17, 0x22, 0x2B);         // skip hover fill
    private static readonly Color HoverTextColor = Color.FromArgb(0xEA, 0xFB, 0xFB);     // skip label on hover

    private readonly ILocalizationService _loc;
    private readonly CountdownTimer _countdown;
    private readonly bool _doubleConfirm;
    private readonly System.Windows.Forms.Timer _uiTimer;

    private readonly Label _headingLabel = new();
    private readonly Label _remainingLabel = new();
    private readonly RoundedButton _skipButton = new();

    // Fonts assigned to the controls above; WinForms does not dispose a Font set on .Font, so the
    // creator owns them and must dispose them (a new reminder is built for every trigger).
    private Font? _headingFont;
    private Font? _remainingFont;
    private Font? _skipFont;

    public ReminderForm(ILocalizationService loc, IMonotonicClock clock, TimeSpan duration, bool doubleConfirm)
    {
        _loc = loc;
        _doubleConfirm = doubleConfirm;
        _countdown = new CountdownTimer(clock);

        BuildLayout();
        ApplyLocalization();

        _countdown.Completed += OnCountdownCompleted;
        _countdown.Start(duration);

        _uiTimer = new System.Windows.Forms.Timer { Interval = 250 };
        _uiTimer.Tick += OnUiTick;
        _uiTimer.Start();

        _loc.LanguageChanged += OnLanguageChanged;
        UpdateRemaining();
    }

    private void BuildLayout()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = BackgroundColor;
        ForeColor = TextColor;
        KeyPreview = true;
        // The window is sized in physical pixels to a share of the monitor, so disable font-based
        // auto-scaling that would otherwise distort the size and centering under high DPI.
        // Actual size/position is set in OnShown (when the DPI-correct working area is known).
        AutoScaleMode = AutoScaleMode.None;

        // Full-width single column; auto-sized content rows centered between percentage spacers.
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Color.Transparent,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));   // top spacer
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // heading
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // remaining
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 46));   // gap before button
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // button
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));   // bottom spacer

        // Anchor.None centers each control horizontally within the full-width column.
        // Sizes match the HTML prototype's fullscreen preview: heading 64px, countdown 42px in CSS
        // pixels, converted to points (pt = css-px * 72/96, DPI-independent) so the window reads at
        // the same scale as the mockup.
        _headingFont = new Font(Font.FontFamily, 48f, FontStyle.Regular);
        _remainingFont = new Font(Font.FontFamily, 32f, FontStyle.Regular);
        _skipFont = new Font(Font.FontFamily, 15f, FontStyle.Bold); // matches the prototype's 20px bold skip label (pt = px * 0.75)

        _headingLabel.AutoSize = true;
        _headingLabel.Anchor = AnchorStyles.None;
        _headingLabel.Font = _headingFont;
        _headingLabel.ForeColor = TextColor;
        _headingLabel.Margin = new Padding(0, 0, 0, 20);

        // Countdown: a modest subtitle below the heading, dimmer.
        _remainingLabel.AutoSize = true;
        _remainingLabel.Anchor = AnchorStyles.None;
        _remainingLabel.Font = _remainingFont;
        _remainingLabel.ForeColor = MutedTextColor;

        // Skip: a rounded, borderless "ghost" action — just the cyan label at rest, with the rounded
        // background filling and the label brightening on hover. Radius and padding match the prototype.
        _skipButton.Anchor = AnchorStyles.None;
        _skipButton.AutoSize = true;
        _skipButton.CornerRadius = 11;
        _skipButton.FlatAppearance.MouseOverBackColor = HoverColor;
        _skipButton.FlatAppearance.MouseDownBackColor = HoverColor;
        _skipButton.BackColor = BackgroundColor;
        _skipButton.ForeColor = SkipTextColor;
        _skipButton.Font = _skipFont;
        _skipButton.Padding = new Padding(38, 13, 38, 13);
        _skipButton.Cursor = Cursors.Hand;
        _skipButton.Click += OnSkipClicked;
        // Brighten the label to match the hover fill (the button repaints itself on hover).
        _skipButton.MouseEnter += (_, _) => _skipButton.ForeColor = HoverTextColor;
        _skipButton.MouseLeave += (_, _) => _skipButton.ForeColor = SkipTextColor;

        layout.Controls.Add(_headingLabel, 0, 1);
        layout.Controls.Add(_remainingLabel, 0, 2);
        layout.Controls.Add(_skipButton, 0, 4);
        Controls.Add(layout);

        AcceptButton = _skipButton;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // Size to 80% of the monitor and center — done here (not in the constructor) so the handle
        // exists and the working area is reported in final, DPI-correct physical pixels.
        var area = Screen.FromHandle(Handle).WorkingArea;
        var w = (int)(area.Width * 0.8);
        var h = (int)(area.Height * 0.8);
        Bounds = new Rectangle(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
    }

    /// <summary>Applies (or re-applies) all localized text. Safe to call on language change.</summary>
    private void ApplyLocalization()
    {
        Text = _loc[StringKeys.ReminderTitle];
        _headingLabel.Text = _loc[StringKeys.ReminderHeading];
        _skipButton.Text = _loc[StringKeys.ReminderSkip];
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        ApplyLocalization();
        UpdateRemaining();
    }

    private void OnUiTick(object? sender, EventArgs e)
    {
        // Update() can complete the countdown, which closes and disposes this form synchronously
        // (see OnCountdownCompleted). Bail out before touching now-disposed controls.
        _countdown.Update();
        if (_countdown.State == CountdownState.Completed)
        {
            return;
        }

        UpdateRemaining();
    }

    private void UpdateRemaining()
    {
        var remaining = _countdown.Remaining;
        var text = $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}";
        _remainingLabel.Text = _loc.Format(StringKeys.ReminderRemaining, text);
    }

    private void OnCountdownCompleted(object? sender, EventArgs e)
    {
        _uiTimer.Stop();
        Close();
    }

    private void OnSkipClicked(object? sender, EventArgs e)
    {
        // Freeze the countdown while confirming; resume from the same value if the user backs out.
        _countdown.Pause();
        var confirmed = SkipConfirmService.Confirm(this, _loc, _doubleConfirm);
        if (confirmed)
        {
            Close();
        }
        else
        {
            _countdown.Resume();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _loc.LanguageChanged -= OnLanguageChanged;
            _countdown.Completed -= OnCountdownCompleted;
            _uiTimer.Tick -= OnUiTick;
            _uiTimer.Dispose();
            _headingFont?.Dispose();
            _remainingFont?.Dispose();
            _skipFont?.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>
    /// A flat, borderless button with rounded corners, owner-drawn so the label and hover fill are
    /// clipped to the same rounded shape (WinForms buttons are otherwise rectangular).
    /// </summary>
    private sealed class RoundedButton : Button
    {
        private bool _hovered;
        private bool _pressed;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer,
                true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
        }

        /// <summary>Corner radius in pixels.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius { get; set; } = 10;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            var previous = Region;
            using var path = BuildPath(new Rectangle(0, 0, Width, Height));
            Region = new Region(path);
            previous?.Dispose();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            base.OnMouseEnter(e);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            base.OnMouseLeave(e);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _pressed = true;
            base.OnMouseDown(mevent);
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _pressed = false;
            base.OnMouseUp(mevent);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = BuildPath(rect);

            var fill = _pressed ? FlatAppearance.MouseDownBackColor
                : _hovered ? FlatAppearance.MouseOverBackColor
                : BackColor;
            using (var brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(
                g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private GraphicsPath BuildPath(Rectangle r)
        {
            var path = new GraphicsPath();
            var d = CornerRadius * 2;
            if (d <= 0 || d > r.Width || d > r.Height)
            {
                path.AddRectangle(r);
                return path;
            }

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
