using BreakMate.App.Forms;
using BreakMate.App.Platform;
using BreakMate.App.Tray;
using BreakMate.Core.Configuration;
using BreakMate.Core.Localization;
using BreakMate.Core.Platform;
using BreakMate.Core.Scheduling;
using BreakMate.Core.Timing;

namespace BreakMate.App;

/// <summary>
/// Composition root and runtime for the tray app. Wires the Core services to the WinForms UI,
/// runs the once-per-second tick that drives the scheduler, and owns the tray/settings/reminder
/// windows. Startup shows only the tray icon (no main window).
/// </summary>
internal sealed class BreakMateApplicationContext : ApplicationContext
{
    private readonly ISystemClock _systemClock = new SystemClock();
    private readonly IMonotonicClock _monotonicClock = new MonotonicClock();
    private readonly INotificationStateProvider _notification = new NotificationStateProvider();
    private readonly IStartupRegistry _startup = new WindowsStartupRegistry();
    private readonly ConfigStore _store;
    private readonly ILocalizationService _loc;
    private readonly ReminderScheduler _scheduler;
    private readonly PauseState _pause;
    private readonly TrayIconController _tray;
    private readonly System.Windows.Forms.Timer _tickTimer;
    private readonly Control _marshaller = new();

    private BreakMateConfig _config;
    private SettingsForm? _settingsForm;
    private ReminderForm? _reminderForm;
    private bool _paused;

    public BreakMateApplicationContext()
    {
        var fileSystem = new WindowsFileSystem();
        var resolver = new ConfigPathResolver(
            fileSystem,
            Path.GetDirectoryName(ExecutablePath) ?? AppContext.BaseDirectory,
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

        _store = new ConfigStore(fileSystem, resolver);
        _config = _store.Load();

        _loc = LocalizationFactory.Create(_config.Language);
        _scheduler = new ReminderScheduler(_config.ReminderMinutes);
        _pause = new PauseState(_monotonicClock);

        // Self-heal the startup registry entry to the current executable path on every launch.
        _startup.Apply(_config.StartWithWindows, ExecutablePath);

        _ = _marshaller.Handle; // force UI-thread handle creation for cross-thread marshaling

        _tray = new TrayIconController(_loc);
        _tray.OpenSettingsRequested += OpenSettings;
        _tray.AboutRequested += ShowAbout;
        _tray.PauseRequested += PauseFor;
        _tray.ResumeRequested += Resume;
        _tray.ExitRequested += ExitApp;

        _tickTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _tickTimer.Tick += OnTick;
        _tickTimer.Start();
    }

    // Spec §九 specifies Environment.ProcessPath for the startup path self-heal; fall back to the
    // WinForms apphost path only if the runtime cannot report it.
    private static string ExecutablePath => Environment.ProcessPath ?? Application.ExecutablePath;

    /// <summary>Wires the single-instance signal so a later instance surfaces this one's settings.</summary>
    public void AttachSingleInstanceSignal(SingleInstanceGuard guard)
    {
        guard.Signaled += () =>
        {
            // Fires on a thread-pool thread; marshal to the UI thread. Guard against the
            // teardown race where the marshaller is disposed between the check and the call.
            if (!_marshaller.IsHandleCreated)
            {
                return;
            }

            try
            {
                _marshaller.BeginInvoke(new Action(OpenSettings));
            }
            catch (ObjectDisposedException)
            {
                // The app is shutting down; nothing to surface.
            }
            catch (InvalidOperationException)
            {
                // Handle destroyed during shutdown; ignore.
            }
        };
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_pause.IsPaused)
        {
            if (!_paused)
            {
                _paused = true;
                _tray.EnterPausedState(_pause.Remaining);
            }
            else
            {
                _tray.UpdatePauseRemaining(_pause.Remaining);
            }

            return; // reminders are suppressed while paused
        }

        if (_paused)
        {
            _paused = false;
            _tray.EnterActiveState();
        }

        if (_reminderForm is not null)
        {
            return; // a reminder is already on screen
        }

        var deferReminders = _notification.GetState().ShouldDeferReminder();
        if (_scheduler.Evaluate(_systemClock.Now, deferReminders))
        {
            ShowReminder();
        }
    }

    private void ShowReminder()
    {
        _reminderForm = new ReminderForm(
            _loc,
            _monotonicClock,
            TimeSpan.FromMinutes(_config.BreakDurationMinutes),
            _config.SkipRequiresDoubleConfirm);
        // Close() already disposes the modeless form; just drop the reference here.
        _reminderForm.FormClosed += (_, _) => _reminderForm = null;
        _reminderForm.Show();
    }

    private void ShowTestReminder()
    {
        if (_reminderForm is null)
        {
            ShowReminder();
        }
        else
        {
            _reminderForm.Activate();
        }
    }

    private void ShowAbout()
    {
        var version = typeof(Program).Assembly.GetName().Version;
        var text = version is null ? "1.0.0" : $"{version.Major}.{version.Minor}.{version.Build}";
        using var about = new AboutForm(_loc, text);
        about.ShowDialog();
    }

    private void OpenSettings()
    {
        if (_settingsForm is null || _settingsForm.IsDisposed)
        {
            _settingsForm = new SettingsForm(_loc, _config);
            _settingsForm.SettingsChanged += OnSettingsChanged;
            _settingsForm.TestReminderRequested += ShowTestReminder;
            _settingsForm.Show();
            return;
        }

        if (!_settingsForm.Visible)
        {
            _settingsForm.Show();
        }

        if (_settingsForm.WindowState == FormWindowState.Minimized)
        {
            _settingsForm.WindowState = FormWindowState.Normal;
        }

        _settingsForm.Activate();
        _settingsForm.BringToFront();
    }

    private void OnSettingsChanged(BreakMateConfig updated)
    {
        _config = updated;
        _store.Save(updated);
        _scheduler.UpdateReminderMinutes(updated.ReminderMinutes);
        _startup.Apply(updated.StartWithWindows, ExecutablePath);
        _loc.SetLanguage(updated.Language); // live refresh across tray + open windows
    }

    private void PauseFor(TimeSpan duration)
    {
        _pause.Pause(duration);
        _paused = true;
        // Pausing suppresses all reminders (spec §6), including one already on screen.
        _reminderForm?.Close();
        _tray.EnterPausedState(_pause.Remaining);
    }

    private void Resume()
    {
        _pause.Resume();
        _paused = false;
        _tray.EnterActiveState();
    }

    private void ExitApp()
    {
        _tickTimer.Stop();
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tickTimer.Dispose();
            _tray.Dispose();
            _settingsForm?.Dispose();
            _reminderForm?.Dispose();
            _marshaller.Dispose();
        }

        base.Dispose(disposing);
    }
}
