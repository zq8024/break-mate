using BreakMate.Core.Scheduling;
using Xunit;

namespace BreakMate.Tests.Scheduling;

public class ReminderMinuteOptionsTests
{
    [Fact]
    public void Compute_Empty_OffersAllStepMarks_AndCanAdd()
    {
        var result = ReminderMinuteOptions.Compute(Array.Empty<int>());

        Assert.Equal(new[] { 0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55 }, result.Available);
        Assert.True(result.CanAdd);
    }

    [Fact]
    public void Compute_ExcludesAlreadyAdded()
    {
        var result = ReminderMinuteOptions.Compute(new[] { 25, 55 });

        Assert.DoesNotContain(25, result.Available);
        Assert.DoesNotContain(55, result.Available);
        Assert.Contains(0, result.Available);
        Assert.True(result.CanAdd);
    }

    [Fact]
    public void Compute_AtMaxCount_CannotAdd()
    {
        var result = ReminderMinuteOptions.Compute(new[] { 0, 5, 10, 15 }); // 4 = MaxCount

        Assert.False(result.CanAdd);
    }

    [Fact]
    public void Compute_BelowMax_CanAdd()
    {
        var result = ReminderMinuteOptions.Compute(new[] { 0, 5, 10 }); // 3 < MaxCount

        Assert.True(result.CanAdd);
    }
}
