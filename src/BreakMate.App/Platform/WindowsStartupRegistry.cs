using BreakMate.Core.Platform;
using Microsoft.Win32;

namespace BreakMate.App.Platform;

/// <summary>
/// Manages the per-user "run at startup" entry under
/// <c>HKCU\Software\Microsoft\Windows\CurrentVersion\Run</c>. Enabling always rewrites the entry
/// with the current executable path, which self-heals a stale path after the app is moved.
/// </summary>
internal sealed class WindowsStartupRegistry : IStartupRegistry
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private readonly string _valueName;

    public WindowsStartupRegistry(string valueName = "BreakMate")
    {
        _valueName = valueName;
    }

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(_valueName) is not null;
    }

    public void Apply(bool enabled, string executablePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
        if (key is null)
        {
            return;
        }

        if (enabled)
        {
            // Quote the path so a path containing spaces is parsed as a single argument.
            key.SetValue(_valueName, $"\"{executablePath}\"");
        }
        else if (key.GetValue(_valueName) is not null)
        {
            key.DeleteValue(_valueName, throwOnMissingValue: false);
        }
    }
}
