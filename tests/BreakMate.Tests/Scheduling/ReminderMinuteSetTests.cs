using BreakMate.Core.Scheduling;
using Xunit;

namespace BreakMate.Tests.Scheduling;

public class ReminderMinuteSetTests
{
    [Fact] // AC-M1: dedup + ascending sort
    public void Normalize_DedupesAndSortsAscending()
    {
        var result = ReminderMinuteSet.Normalize(new[] { 55, 25, 25 });

        Assert.Equal(new[] { 25, 55 }, result);
    }

    [Fact] // AC-M1: drop out-of-range values
    public void Normalize_DropsOutOfRangeValues()
    {
        var result = ReminderMinuteSet.Normalize(new[] { -1, 0, 30, 59, 60, 100 });

        Assert.Equal(new[] { 0, 30, 59 }, result);
    }

    [Fact] // AC-M2: empty is valid (never)
    public void Normalize_Empty_ReturnsEmpty()
    {
        Assert.Empty(ReminderMinuteSet.Normalize(Array.Empty<int>()));
    }

    [Fact] // AC-M2: null treated as empty
    public void Normalize_Null_ReturnsEmpty()
    {
        Assert.Empty(ReminderMinuteSet.Normalize(null));
    }

    [Fact] // AC-M3: cap at MaxCount entries
    public void Normalize_CapsAtMaxCount()
    {
        var input = Enumerable.Range(0, 60); // 60 distinct valid minutes

        var result = ReminderMinuteSet.Normalize(input);

        Assert.Equal(ReminderMinuteSet.MaxCount, result.Count);
        Assert.Equal(Enumerable.Range(0, ReminderMinuteSet.MaxCount), result); // lowest kept, ascending
    }
}
