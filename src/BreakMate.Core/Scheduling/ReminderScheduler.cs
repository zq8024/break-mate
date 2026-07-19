namespace BreakMate.Core.Scheduling;

/// <summary>
/// Decides when a break reminder should fire, driven by periodic <see cref="Evaluate"/> calls
/// (roughly once per second). Rules:
/// <list type="bullet">
///   <item>Fire when the current wall-clock minute is in the reminder set.</item>
///   <item>Each minute fires at most once per hour (independent of tick frequency).</item>
///   <item>No startup back-fill: the minute in progress at startup is treated as already handled.</item>
///   <item>No sleep back-fill: after a time jump, only the current minute can fire — missed minutes are skipped.</item>
///   <item>If the user is busy (full-screen/DND) when a reminder is due, defer it until they are free.</item>
/// </list>
/// This type is pure logic over injected time and busy state, so it is fully unit-testable.
/// </summary>
public sealed class ReminderScheduler
{
    private HashSet<int> _reminderMinutes;
    private long _currentHourBucket;
    private readonly HashSet<int> _firedThisHour = new();
    private bool _reminderDeferred;
    private bool _primed;

    public ReminderScheduler(IEnumerable<int> reminderMinutes)
    {
        _reminderMinutes = new HashSet<int>(ReminderMinuteSet.Normalize(reminderMinutes));
    }

    /// <summary>Replaces the active reminder minutes (e.g. after a settings change).</summary>
    public void UpdateReminderMinutes(IEnumerable<int> reminderMinutes)
    {
        _reminderMinutes = new HashSet<int>(ReminderMinuteSet.Normalize(reminderMinutes));
    }

    /// <summary>
    /// Evaluates a single tick. <paramref name="deferReminders"/> is true when the user is busy
    /// (full-screen/DND). Returns whether the reminder window should be shown now.
    /// </summary>
    public bool Evaluate(DateTimeOffset now, bool deferReminders)
    {
        var hourBucket = HourBucketOf(now);

        if (!_primed)
        {
            // First evaluation: adopt the current hour and treat the in-progress minute as
            // already handled so startup never fires an immediate reminder.
            _currentHourBucket = hourBucket;
            _firedThisHour.Add(now.Minute);
            _primed = true;
            return false;
        }

        if (hourBucket != _currentHourBucket)
        {
            // Hour rolled over (or the clock jumped): reset per-hour dedup state.
            _currentHourBucket = hourBucket;
            _firedThisHour.Clear();
        }

        // A previously deferred reminder fires as soon as the user is free again.
        if (_reminderDeferred)
        {
            if (deferReminders)
            {
                return false;
            }

            _reminderDeferred = false;
            return true;
        }

        var minute = now.Minute;
        if (!_reminderMinutes.Contains(minute) || _firedThisHour.Contains(minute))
        {
            return false;
        }

        // This minute is now consumed for the current hour regardless of outcome.
        _firedThisHour.Add(minute);

        if (deferReminders)
        {
            _reminderDeferred = true;
            return false;
        }

        return true;
    }

    private static long HourBucketOf(DateTimeOffset now) =>
        ((long)now.Year * 100 + now.Month) * 100_00 + now.Day * 100 + now.Hour;
}
