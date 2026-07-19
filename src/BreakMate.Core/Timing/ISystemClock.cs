namespace BreakMate.Core.Timing;

/// <summary>
/// Wall-clock source used only for deciding <em>when</em> a reminder minute has arrived.
/// It is deliberately separate from <see cref="IMonotonicClock"/>: reminder matching follows
/// the system clock (so it tracks NTP/manual changes), while countdown timing must not.
/// </summary>
public interface ISystemClock
{
    /// <summary>Current local wall-clock time.</summary>
    DateTimeOffset Now { get; }
}
