using System.Runtime.InteropServices;

namespace BreakMate.App.Tray;

/// <summary>
/// Listens for the "TaskbarCreated" broadcast that Explorer sends after it (re)starts, so the
/// tray icon can be re-registered. Uses a hidden top-level window — a true message-only
/// (HWND_MESSAGE) window would not receive broadcast messages.
/// </summary>
internal sealed partial class TaskbarCreatedListener : NativeWindow, IDisposable
{
    private readonly uint _taskbarCreatedMessage;

    public TaskbarCreatedListener()
    {
        _taskbarCreatedMessage = RegisterWindowMessage("TaskbarCreated");
        CreateHandle(new CreateParams());
    }

    /// <summary>Raised when Explorer signals that the taskbar (and notification area) was recreated.</summary>
    public event Action? TaskbarCreated;

    protected override void WndProc(ref Message m)
    {
        // Guard against a failed RegisterWindowMessage (returns 0), which would otherwise match WM_NULL.
        if (_taskbarCreatedMessage != 0 && m.Msg == _taskbarCreatedMessage)
        {
            TaskbarCreated?.Invoke();
        }

        base.WndProc(ref m);
    }

    public void Dispose() => DestroyHandle();

    // LibraryImport uses the exact entry-point name (no automatic A/W suffixing), so target the
    // Unicode export explicitly.
    [LibraryImport("user32.dll", EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterWindowMessage(string message);
}
