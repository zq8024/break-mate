namespace BreakMate.Core.Timing;

/// <summary>
/// Monotonic time source for countdown timing. It only moves forward and is immune to system
/// clock changes, NTP corrections, time-zone shifts, and DST (implemented over Stopwatch /
/// Environment.TickCount64 in production). Never use the wall clock for a countdown.
/// </summary>
public interface IMonotonicClock
{
    /// <summary>Monotonically increasing elapsed time since an arbitrary fixed origin.</summary>
    TimeSpan Elapsed { get; }
}
