namespace BreakMate.Core.Platform;

/// <summary>
/// Reports the user's current notification/attention state so reminders can be deferred while
/// the user is busy. Backed by SHQueryUserNotificationState in production.
/// </summary>
public interface INotificationStateProvider
{
    UserNotificationState GetState();
}

/// <summary>
/// Subset of the Win32 QUERY_USER_NOTIFICATION_STATE values relevant to deferral.
/// </summary>
public enum UserNotificationState
{
    /// <summary>Normal — reminders may be shown.</summary>
    Normal = 0,

    /// <summary>A full-screen application (not D3D) is running or the login screen is up.</summary>
    NotPresent = 1,

    /// <summary>Focus Assist / a full-screen app the user should not be interrupted from (QUNS_BUSY).</summary>
    Busy = 2,

    /// <summary>A full-screen D3D application (game) is running (QUNS_RUNNING_D3D_FULL_SCREEN).</summary>
    RunningD3DFullScreen = 3,

    /// <summary>Presentation mode is active (QUNS_PRESENTATION_MODE).</summary>
    PresentationMode = 4,

    /// <summary>Windows is accepting notifications and the user is present (QUNS_ACCEPTS_NOTIFICATIONS).</summary>
    AcceptsNotifications = 5,

    /// <summary>Quiet time (first hour after OOBE).</summary>
    QuietTime = 6,
}

/// <summary>Helpers for interpreting <see cref="UserNotificationState"/>.</summary>
public static class UserNotificationStateExtensions
{
    /// <summary>
    /// True when a reminder should be deferred: Focus Assist (Busy), a full-screen D3D game,
    /// or presentation mode — matching the spec's deferral triggers.
    /// </summary>
    public static bool ShouldDeferReminder(this UserNotificationState state) => state is
        UserNotificationState.Busy or
        UserNotificationState.RunningD3DFullScreen or
        UserNotificationState.PresentationMode;
}
