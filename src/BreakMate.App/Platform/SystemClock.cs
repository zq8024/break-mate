using BreakMate.Core.Timing;

namespace BreakMate.App.Platform;

/// <summary>Wall-clock source backed by the live system time.</summary>
internal sealed class SystemClock : ISystemClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}
