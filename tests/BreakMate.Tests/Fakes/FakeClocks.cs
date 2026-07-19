using BreakMate.Core.Timing;

namespace BreakMate.Tests.Fakes;

/// <summary>Manually-advanced monotonic clock for deterministic countdown/pause tests.</summary>
public sealed class FakeMonotonicClock : IMonotonicClock
{
    public TimeSpan Elapsed { get; private set; }

    public void Advance(TimeSpan by) => Elapsed += by;

    public void AdvanceSeconds(double seconds) => Advance(TimeSpan.FromSeconds(seconds));
}
