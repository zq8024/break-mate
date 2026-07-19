using BreakMate.App.Platform;
using BreakMate.Core.Formatting;
using BreakMate.Core.Localization;

namespace BreakMate.App.Tray;

/// <summary>
/// Owns the <see cref="NotifyIcon"/> and its context menu. Rebuilds menu text on language change,
/// swaps between active/paused icon and the Pause/Resume menu shape, and re-registers the icon
/// when Explorer restarts (TaskbarCreated).
/// </summary>
internal sealed class TrayIconController : IDisposable
{
    private readonly ILocalizationService _loc;
    private readonly TrayIconFactory _iconFactory;
    private readonly NotifyIcon _notifyIcon;
    private readonly TaskbarCreatedListener _taskbarListener;
    private readonly Icon _activeIcon;
    private readonly Icon _pausedIcon;

    private bool _isPaused;
    private TimeSpan _pauseRemaining;

    public TrayIconController(ILocalizationService loc)
    {
        _loc = loc;
        _iconFactory = new TrayIconFactory();
        _activeIcon = _iconFactory.CreateActive();
        _pausedIcon = _iconFactory.CreatePaused();

        _notifyIcon = new NotifyIcon
        {
            Icon = _activeIcon,
            Visible = true,
            ContextMenuStrip = new ContextMenuStrip(),
        };
        _notifyIcon.MouseClick += OnMouseClick;

        _taskbarListener = new TaskbarCreatedListener();
        _taskbarListener.TaskbarCreated += OnTaskbarCreated;

        _loc.LanguageChanged += OnLanguageChanged;
        Refresh();
    }

    public event Action? BreakNowRequested;
    public event Action? OpenSettingsRequested;
    public event Action? AboutRequested;
    public event Action<TimeSpan>? PauseRequested;
    public event Action? ResumeRequested;
    public event Action? ExitRequested;

    /// <summary>Enters the active (running) state: normal icon, non-paused menu shape.</summary>
    public void EnterActiveState()
    {
        _isPaused = false;
        _notifyIcon.Icon = _activeIcon;
        RebuildMenu();
        UpdateTooltip();
    }

    /// <summary>Enters the paused state: gray icon, Resume menu, tooltip with remaining time.</summary>
    public void EnterPausedState(TimeSpan remaining)
    {
        _isPaused = true;
        _pauseRemaining = remaining;
        _notifyIcon.Icon = _pausedIcon;
        RebuildMenu();
        UpdateTooltip();
    }

    /// <summary>Updates only the tooltip's remaining pause time (no menu rebuild).</summary>
    public void UpdatePauseRemaining(TimeSpan remaining)
    {
        _pauseRemaining = remaining;
        UpdateTooltip();
    }

    /// <summary>Rebuilds menu labels and tooltip for the current language and state.</summary>
    private void Refresh()
    {
        RebuildMenu();
        UpdateTooltip();
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => Refresh();

    private void UpdateTooltip()
    {
        _notifyIcon.Text = TrayFormat.ClampTooltip(_isPaused
            ? _loc.Format(StringKeys.TrayTooltipPaused, TrayFormat.RemainingCompact(_pauseRemaining))
            : _loc[StringKeys.TrayTooltipActive]);
    }

    private void RebuildMenu()
    {
        var menu = _notifyIcon.ContextMenuStrip!;

        // Dispose the previous items (Clear alone would orphan them on every rebuild).
        foreach (var item in menu.Items.Cast<ToolStripItem>().ToList())
        {
            item.Dispose();
        }

        menu.Items.Clear();

        // Order: Break now, Pause/Resume, ──, Settings, About, ──, Exit.
        menu.Items.Add(_loc[StringKeys.TrayBreakNow], null, (_, _) => BreakNowRequested?.Invoke());

        if (_isPaused)
        {
            menu.Items.Add(_loc[StringKeys.TrayResume], null, (_, _) => ResumeRequested?.Invoke());
        }
        else
        {
            var pauseRoot = new ToolStripMenuItem(_loc[StringKeys.TrayPause]);
            foreach (var option in PauseOption.All)
            {
                var duration = option.Duration;
                pauseRoot.DropDownItems.Add(_loc[option.StringKey], null, (_, _) => PauseRequested?.Invoke(duration));
            }

            menu.Items.Add(pauseRoot);
        }

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_loc[StringKeys.TraySettings], null, (_, _) => OpenSettingsRequested?.Invoke());
        menu.Items.Add(_loc[StringKeys.TrayAbout], null, (_, _) => AboutRequested?.Invoke());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_loc[StringKeys.TrayExit], null, (_, _) => ExitRequested?.Invoke());
    }

    private void OnMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            OpenSettingsRequested?.Invoke();
        }
    }

    private void OnTaskbarCreated()
    {
        // Explorer restarted: re-register the icon by toggling visibility.
        _notifyIcon.Visible = false;
        _notifyIcon.Visible = true;
    }

    public void Dispose()
    {
        _loc.LanguageChanged -= OnLanguageChanged;
        _notifyIcon.Visible = false;
        _notifyIcon.MouseClick -= OnMouseClick;
        _notifyIcon.ContextMenuStrip?.Dispose();
        _notifyIcon.Dispose();
        _taskbarListener.TaskbarCreated -= OnTaskbarCreated;
        _taskbarListener.Dispose();
        _activeIcon.Dispose();
        _pausedIcon.Dispose();
        _iconFactory.Dispose();
    }
}
