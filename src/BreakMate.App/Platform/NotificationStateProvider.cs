using System.Runtime.InteropServices;
using BreakMate.Core.Platform;

namespace BreakMate.App.Platform;

/// <summary>
/// Reads the Windows notification state via SHQueryUserNotificationState so reminders can be
/// deferred during full-screen apps, games, presentations, or Focus Assist.
/// </summary>
internal sealed partial class NotificationStateProvider : INotificationStateProvider
{
    public UserNotificationState GetState()
    {
        var hr = SHQueryUserNotificationState(out var state);
        if (hr != 0)
        {
            // If the query fails we must not silently swallow reminders — assume normal.
            return UserNotificationState.Normal;
        }

        return state switch
        {
            QueryUserNotificationState.QUNS_NOT_PRESENT => UserNotificationState.NotPresent,
            QueryUserNotificationState.QUNS_BUSY => UserNotificationState.Busy,
            QueryUserNotificationState.QUNS_RUNNING_D3D_FULL_SCREEN => UserNotificationState.RunningD3DFullScreen,
            QueryUserNotificationState.QUNS_PRESENTATION_MODE => UserNotificationState.PresentationMode,
            QueryUserNotificationState.QUNS_ACCEPTS_NOTIFICATIONS => UserNotificationState.AcceptsNotifications,
            QueryUserNotificationState.QUNS_QUIET_TIME => UserNotificationState.QuietTime,
            _ => UserNotificationState.Normal,
        };
    }

    private enum QueryUserNotificationState
    {
        QUNS_NOT_PRESENT = 1,
        QUNS_BUSY = 2,
        QUNS_RUNNING_D3D_FULL_SCREEN = 3,
        QUNS_PRESENTATION_MODE = 4,
        QUNS_ACCEPTS_NOTIFICATIONS = 5,
        QUNS_QUIET_TIME = 6,
        QUNS_APP = 7,
    }

    [LibraryImport("shell32.dll")]
    private static partial int SHQueryUserNotificationState(out QueryUserNotificationState state);
}
