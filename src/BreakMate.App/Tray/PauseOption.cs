using BreakMate.Core.Localization;

namespace BreakMate.App.Tray;

/// <summary>A selectable pause duration for the tray "Pause" submenu.</summary>
/// <param name="StringKey">Localization key for the menu label.</param>
/// <param name="Duration">How long the pause lasts.</param>
internal readonly record struct PauseOption(string StringKey, TimeSpan Duration)
{
    /// <summary>The pause durations offered by the tray menu (30 min / 1 / 2 / 3 / 5 hours).</summary>
    public static IReadOnlyList<PauseOption> All { get; } = new[]
    {
        new PauseOption(StringKeys.TrayPause30m, TimeSpan.FromMinutes(30)),
        new PauseOption(StringKeys.TrayPause1h, TimeSpan.FromHours(1)),
        new PauseOption(StringKeys.TrayPause2h, TimeSpan.FromHours(2)),
        new PauseOption(StringKeys.TrayPause3h, TimeSpan.FromHours(3)),
        new PauseOption(StringKeys.TrayPause5h, TimeSpan.FromHours(5)),
    };
}
