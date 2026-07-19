using BreakMate.Core.Timing;
using BreakMate.Tests.Fakes;
using Xunit;

namespace BreakMate.Tests.Timing;

public class CountdownTimerTests
{
    [Fact]
    public void Start_SetsRunningAndFullRemaining()
    {
        var clock = new FakeMonotonicClock();
        var timer = new CountdownTimer(clock);

        timer.Start(TimeSpan.FromMinutes(5));

        Assert.Equal(CountdownState.Running, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(5), timer.Remaining);
    }

    [Fact] // AC-T1: monotonic — only monotonic ticks reduce remaining
    public void Remaining_DecreasesWithMonotonicElapsedOnly()
    {
        var clock = new FakeMonotonicClock();
        var timer = new CountdownTimer(clock);
        timer.Start(TimeSpan.FromMinutes(5));

        clock.AdvanceSeconds(60);

        Assert.Equal(TimeSpan.FromMinutes(4), timer.Remaining);
    }

    [Fact] // AC-T2: pause freezes remaining; resume continues (no reset)
    public void PauseResume_ContinuesFromFrozenRemaining()
    {
        var clock = new FakeMonotonicClock();
        var timer = new CountdownTimer(clock);
        timer.Start(TimeSpan.FromMinutes(5));

        clock.AdvanceSeconds(60);      // 4:00 left
        timer.Pause();
        var frozen = timer.Remaining;
        clock.AdvanceSeconds(120);     // time passes while paused
        Assert.Equal(frozen, timer.Remaining); // still frozen at 4:00

        timer.Resume();
        clock.AdvanceSeconds(60);      // one more minute after resume
        Assert.Equal(TimeSpan.FromMinutes(3), timer.Remaining);
    }

    [Fact] // AC-T2: completion event fires once at zero
    public void Update_RaisesCompletedOnceAtZero()
    {
        var clock = new FakeMonotonicClock();
        var timer = new CountdownTimer(clock);
        var completedCount = 0;
        timer.Completed += (_, _) => completedCount++;
        timer.Start(TimeSpan.FromMinutes(1));

        clock.AdvanceSeconds(59);
        timer.Update();
        Assert.Equal(0, completedCount);

        clock.AdvanceSeconds(1);
        timer.Update();
        timer.Update(); // extra ticks must not re-raise
        Assert.Equal(1, completedCount);
        Assert.Equal(CountdownState.Completed, timer.State);
        Assert.Equal(TimeSpan.Zero, timer.Remaining);
    }

    [Fact] // AC-T1: pausing across a large elapsed jump does not over-consume
    public void Remaining_NeverNegative()
    {
        var clock = new FakeMonotonicClock();
        var timer = new CountdownTimer(clock);
        timer.Start(TimeSpan.FromMinutes(1));

        clock.AdvanceSeconds(500);

        Assert.Equal(TimeSpan.Zero, timer.Remaining);
    }
}
