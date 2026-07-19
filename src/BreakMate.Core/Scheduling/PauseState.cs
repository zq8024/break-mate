using BreakMate.Core.Timing;

namespace BreakMate.Core.Scheduling;

/// <summary>
/// Tracks a manual pause window (chosen from the tray). Uses an <see cref="IMonotonicClock"/> so
/// the remaining pause time is immune to system-clock changes. While paused, all reminders are
/// suppressed. The pause auto-expires; it can also be ended early via <see cref="Resume"/>.
/// </summary>
public sealed class PauseState
{
    private readonly IMonotonicClock _clock;
    private TimeSpan _activeUntil;
    private bool _active;

    public PauseState(IMonotonicClock clock)
    {
        _clock = clock;
    }

    /// <summary>Begins a pause of the given length, replacing any current pause.</summary>
    public void Pause(TimeSpan duration)
    {
        _activeUntil = _clock.Elapsed + duration;
        _active = true;
    }

    /// <summary>Ends the pause immediately.</summary>
    public void Resume() => _active = false;

    /// <summary>True while the pause window is still in effect.</summary>
    public bool IsPaused
    {
        get
        {
            if (_active && _clock.Elapsed >= _activeUntil)
            {
                _active = false;
            }

            return _active;
        }
    }

    /// <summary>Time left in the current pause, or <see cref="TimeSpan.Zero"/> when not paused.</summary>
    public TimeSpan Remaining => IsPaused ? _activeUntil - _clock.Elapsed : TimeSpan.Zero;
}
