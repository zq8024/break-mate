namespace BreakMate.Core.Scheduling;

/// <summary>
/// Computes the choices offered by the settings "add reminder minute" dropdown: whole-hour marks
/// in a fixed step, minus the minutes already configured, plus whether adding is still allowed
/// under the <see cref="ReminderMinuteSet.MaxCount"/> limit.
/// </summary>
public static class ReminderMinuteOptions
{
    /// <summary>Step between selectable marks (0, 5, 10, … 55).</summary>
    public const int Step = 5;

    /// <summary>The available marks and whether the add control should be enabled.</summary>
    /// <param name="Available">Step marks not already present, ascending.</param>
    /// <param name="CanAdd">True when adding is allowed (under the limit and something is available).</param>
    public readonly record struct Result(IReadOnlyList<int> Available, bool CanAdd);

    /// <summary>Computes the dropdown options for the given already-selected minutes.</summary>
    public static Result Compute(IReadOnlyCollection<int> existing)
    {
        var taken = new HashSet<int>(existing);
        var available = new List<int>();
        for (var m = ReminderMinuteSet.MinMinute; m <= ReminderMinuteSet.MaxMinute; m += Step)
        {
            if (!taken.Contains(m))
            {
                available.Add(m);
            }
        }

        var canAdd = existing.Count < ReminderMinuteSet.MaxCount && available.Count > 0;
        return new Result(available, canAdd);
    }
}
