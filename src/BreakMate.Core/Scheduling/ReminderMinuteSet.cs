namespace BreakMate.Core.Scheduling;

/// <summary>
/// Normalization rules for the list of reminder minutes-of-the-hour.
/// Valid values are integers 0-59; the result is de-duplicated, sorted ascending,
/// and capped at <see cref="MaxCount"/> entries. An empty list is valid and means
/// "never remind".
/// </summary>
public static class ReminderMinuteSet
{
    /// <summary>Lowest valid minute value.</summary>
    public const int MinMinute = 0;

    /// <summary>Highest valid minute value.</summary>
    public const int MaxMinute = 59;

    /// <summary>Maximum number of reminder minutes retained after normalization.</summary>
    public const int MaxCount = 4;

    /// <summary>
    /// Normalizes an arbitrary sequence of minute values: drops out-of-range values,
    /// removes duplicates, sorts ascending, and keeps at most <see cref="MaxCount"/> entries.
    /// A null input is treated as empty.
    /// </summary>
    public static IReadOnlyList<int> Normalize(IEnumerable<int>? minutes)
    {
        if (minutes is null)
        {
            return Array.Empty<int>();
        }

        var normalized = minutes
            .Where(m => m is >= MinMinute and <= MaxMinute)
            .Distinct()
            .OrderBy(m => m)
            .Take(MaxCount)
            .ToArray();

        return normalized;
    }
}
