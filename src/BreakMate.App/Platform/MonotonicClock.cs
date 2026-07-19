using System.Diagnostics;
using BreakMate.Core.Timing;

namespace BreakMate.App.Platform;

/// <summary>
/// Monotonic clock backed by <see cref="Stopwatch"/>, which is unaffected by system-clock
/// changes, NTP corrections, time-zone shifts, and DST.
/// </summary>
internal sealed class MonotonicClock : IMonotonicClock
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    public TimeSpan Elapsed => _stopwatch.Elapsed;
}
