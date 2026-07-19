namespace BreakMate.Core.Configuration;

/// <summary>Canonical default values for <see cref="BreakMateConfig"/>.</summary>
public static class ConfigDefaults
{
    /// <summary>Default reminder minutes: 25 and 55.</summary>
    public static IReadOnlyList<int> ReminderMinutes { get; } = new[] { 25, 55 };

    /// <summary>Default break duration in minutes.</summary>
    public const int BreakDurationMinutes = 5;

    /// <summary>Default double-confirm setting.</summary>
    public const bool SkipRequiresDoubleConfirm = true;

    /// <summary>Default language code.</summary>
    public const string Language = LanguageCodes.Default;

    /// <summary>Default start-with-Windows setting.</summary>
    public const bool StartWithWindows = true;

    /// <summary>Allowed break-duration values.</summary>
    public static IReadOnlyList<int> AllowedBreakDurations { get; } = new[] { 5, 10, 15, 20, 30 };

    /// <summary>Creates a fresh config populated entirely with default values.</summary>
    public static BreakMateConfig Create() => new()
    {
        ReminderMinutes = ReminderMinutes.ToArray(),
        BreakDurationMinutes = BreakDurationMinutes,
        SkipRequiresDoubleConfirm = SkipRequiresDoubleConfirm,
        Language = Language,
        StartWithWindows = StartWithWindows,
    };
}
