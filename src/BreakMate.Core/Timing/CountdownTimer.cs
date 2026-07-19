namespace BreakMate.Core.Timing;

/// <summary>Lifecycle state of a <see cref="CountdownTimer"/>.</summary>
public enum CountdownState
{
    Idle,
    Running,
    Paused,
    Completed,
}

/// <summary>
/// A break countdown driven by an <see cref="IMonotonicClock"/> so it is immune to wall-clock
/// changes. Pausing (e.g. while a skip-confirmation dialog is open) freezes the remaining time;
/// resuming continues from that exact value without resetting. Call <see cref="Update"/> on each
/// tick to let it detect completion and raise <see cref="Completed"/> once.
/// </summary>
public sealed class CountdownTimer
{
    private readonly IMonotonicClock _clock;
    private TimeSpan _duration;
    private TimeSpan _startedAt;
    private TimeSpan _pausedAccumulated;
    private TimeSpan _pauseStartedAt;

    public CountdownTimer(IMonotonicClock clock)
    {
        _clock = clock;
    }

    public CountdownState State { get; private set; } = CountdownState.Idle;

    /// <summary>Raised once when the countdown reaches zero.</summary>
    public event EventHandler? Completed;

    /// <summary>Time left, never negative. Zero once completed.</summary>
    public TimeSpan Remaining
    {
        get
        {
            switch (State)
            {
                case CountdownState.Idle:
                    return _duration;
                case CountdownState.Completed:
                    return TimeSpan.Zero;
                case CountdownState.Paused:
                    return Clamp(_duration - (_pauseStartedAt - _startedAt - _pausedAccumulated));
                default:
                    return Clamp(_duration - Consumed());
            }
        }
    }

    /// <summary>Starts (or restarts) the countdown for <paramref name="duration"/>.</summary>
    public void Start(TimeSpan duration)
    {
        _duration = duration;
        _startedAt = _clock.Elapsed;
        _pausedAccumulated = TimeSpan.Zero;
        State = duration <= TimeSpan.Zero ? CountdownState.Completed : CountdownState.Running;
        if (State == CountdownState.Completed)
        {
            Completed?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Freezes the remaining time. No-op unless currently running.</summary>
    public void Pause()
    {
        if (State != CountdownState.Running)
        {
            return;
        }

        _pauseStartedAt = _clock.Elapsed;
        State = CountdownState.Paused;
    }

    /// <summary>Resumes from the frozen remaining time. No-op unless currently paused.</summary>
    public void Resume()
    {
        if (State != CountdownState.Paused)
        {
            return;
        }

        _pausedAccumulated += _clock.Elapsed - _pauseStartedAt;
        State = CountdownState.Running;
    }

    /// <summary>Recomputes state; raises <see cref="Completed"/> once if the countdown hit zero.</summary>
    public void Update()
    {
        if (State == CountdownState.Running && Consumed() >= _duration)
        {
            State = CountdownState.Completed;
            Completed?.Invoke(this, EventArgs.Empty);
        }
    }

    private TimeSpan Consumed() => _clock.Elapsed - _startedAt - _pausedAccumulated;

    private static TimeSpan Clamp(TimeSpan value) => value < TimeSpan.Zero ? TimeSpan.Zero : value;
}
