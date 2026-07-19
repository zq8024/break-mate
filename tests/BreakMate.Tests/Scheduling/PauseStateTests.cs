using BreakMate.Core.Scheduling;
using BreakMate.Tests.Fakes;
using Xunit;

namespace BreakMate.Tests.Scheduling;

public class PauseStateTests
{
    [Fact]
    public void Pause_IsActiveUntilDurationElapses()
    {
        var clock = new FakeMonotonicClock();
        var pause = new PauseState(clock);

        pause.Pause(TimeSpan.FromMinutes(30));
        Assert.True(pause.IsPaused);

        clock.Advance(TimeSpan.FromMinutes(29));
        Assert.True(pause.IsPaused);
        Assert.Equal(TimeSpan.FromMinutes(1), pause.Remaining);

        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.False(pause.IsPaused);
        Assert.Equal(TimeSpan.Zero, pause.Remaining);
    }

    [Fact]
    public void Resume_EndsPauseEarly()
    {
        var clock = new FakeMonotonicClock();
        var pause = new PauseState(clock);
        pause.Pause(TimeSpan.FromHours(2));

        pause.Resume();

        Assert.False(pause.IsPaused);
    }

    [Fact] // monotonic: not affected by wall-clock reasoning, only monotonic elapsed
    public void Remaining_TracksMonotonicElapsed()
    {
        var clock = new FakeMonotonicClock();
        var pause = new PauseState(clock);
        pause.Pause(TimeSpan.FromHours(1));

        clock.Advance(TimeSpan.FromMinutes(15));

        Assert.Equal(TimeSpan.FromMinutes(45), pause.Remaining);
    }
}
