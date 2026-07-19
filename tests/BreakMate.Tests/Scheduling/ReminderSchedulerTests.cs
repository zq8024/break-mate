using BreakMate.Core.Scheduling;
using Xunit;

namespace BreakMate.Tests.Scheduling;

public class ReminderSchedulerTests
{
    private static DateTimeOffset At(int hour, int minute, int second = 0) =>
        new(2026, 7, 19, hour, minute, second, TimeSpan.Zero);

    [Fact] // AC-S1: fires once per minute, re-fires same minute next hour
    public void Evaluate_FiresOncePerMinute_AndAgainNextHour()
    {
        var scheduler = new ReminderScheduler(new[] { 25, 55 });
        scheduler.Evaluate(At(9, 0), false); // prime at 09:00

        Assert.True(scheduler.Evaluate(At(9, 25, 0), false));   // first tick in :25 fires
        Assert.False(scheduler.Evaluate(At(9, 25, 30), false)); // same minute, no re-fire
        Assert.False(scheduler.Evaluate(At(9, 26, 0), false));  // not a reminder minute
        Assert.True(scheduler.Evaluate(At(10, 25, 0), false));  // :25 next hour fires again
    }

    [Fact] // AC-S1: multiple reminder minutes in the same hour
    public void Evaluate_FiresForEachReminderMinuteInHour()
    {
        var scheduler = new ReminderScheduler(new[] { 25, 55 });
        scheduler.Evaluate(At(9, 0), false);

        Assert.True(scheduler.Evaluate(At(9, 25), false));
        Assert.True(scheduler.Evaluate(At(9, 55), false));
    }

    [Fact] // AC-S2: no startup back-fill when starting on a reminder minute
    public void Evaluate_StartingOnReminderMinute_DoesNotBackFire()
    {
        var scheduler = new ReminderScheduler(new[] { 25, 55 });

        // Prime exactly at 09:25 — must NOT fire immediately.
        Assert.False(scheduler.Evaluate(At(9, 25, 10), false));
        Assert.False(scheduler.Evaluate(At(9, 25, 40), false));
        // Next reminder minute this hour still fires.
        Assert.True(scheduler.Evaluate(At(9, 55), false));
        // And :25 fires next hour.
        Assert.True(scheduler.Evaluate(At(10, 25), false));
    }

    [Fact] // AC-S3: sleep/wake time jump does not back-fill skipped minutes
    public void Evaluate_TimeJumpAcrossMissedMinutes_DoesNotBackFill()
    {
        var scheduler = new ReminderScheduler(new[] { 10, 25, 40, 55 });
        scheduler.Evaluate(At(9, 0), false); // prime 09:00

        // Jump from 09:00 straight to 11:40 (skips 09:10..11:25). Only the current minute fires.
        Assert.True(scheduler.Evaluate(At(11, 40), false));
        // It fired once; a second tick in the same minute does not re-fire.
        Assert.False(scheduler.Evaluate(At(11, 40, 30), false));
    }

    [Fact] // AC-S4: busy state defers the reminder, then it fires once free
    public void Evaluate_BusyAtDueMinute_DefersUntilFree()
    {
        var scheduler = new ReminderScheduler(new[] { 25 });
        scheduler.Evaluate(At(9, 0), false);

        // Due at :25 but user is busy -> deferred, not shown.
        Assert.False(scheduler.Evaluate(At(9, 25), deferReminders: true));
        Assert.False(scheduler.Evaluate(At(9, 26), deferReminders: true));
        // User becomes free -> the deferred reminder fires now (even though minute changed).
        Assert.True(scheduler.Evaluate(At(9, 27), deferReminders: false));
        // And only once.
        Assert.False(scheduler.Evaluate(At(9, 28), deferReminders: false));
    }

    [Fact]
    public void Evaluate_EmptyReminderSet_NeverFires()
    {
        var scheduler = new ReminderScheduler(Array.Empty<int>());
        scheduler.Evaluate(At(9, 0), false);

        for (var m = 0; m < 60; m++)
        {
            Assert.False(scheduler.Evaluate(At(9, m), false));
        }
    }

    [Fact]
    public void UpdateReminderMinutes_TakesEffectOnNextEvaluate()
    {
        var scheduler = new ReminderScheduler(new[] { 25 });
        scheduler.Evaluate(At(9, 0), false);
        scheduler.UpdateReminderMinutes(new[] { 30 });

        Assert.False(scheduler.Evaluate(At(9, 25), false));
        Assert.True(scheduler.Evaluate(At(9, 30), false));
    }
}
