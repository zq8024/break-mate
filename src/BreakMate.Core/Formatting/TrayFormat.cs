namespace BreakMate.Core.Formatting;

/// <summary>Pure formatting helpers for the tray tooltip.</summary>
public static class TrayFormat
{
    /// <summary>NotifyIcon tooltip text is limited to 63 characters.</summary>
    public const int MaxTooltipLength = 63;

    /// <summary>
    /// Formats a remaining duration compactly, rounding up to whole minutes: "H:MM" when there is
    /// at least one hour, otherwise "N min".
    /// </summary>
    public static string RemainingCompact(TimeSpan value)
    {
        var rounded = TimeSpan.FromMinutes(Math.Ceiling(value.TotalMinutes));
        return rounded.Hours > 0
            ? $"{(int)rounded.TotalHours}:{rounded.Minutes:D2}"
            : $"{rounded.Minutes} min";
    }

    /// <summary>Clamps tooltip text to the NotifyIcon length limit.</summary>
    public static string ClampTooltip(string text) =>
        text.Length <= MaxTooltipLength ? text : text[..MaxTooltipLength];
}
