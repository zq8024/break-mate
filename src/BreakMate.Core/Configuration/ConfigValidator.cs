using BreakMate.Core.Scheduling;

namespace BreakMate.Core.Configuration;

/// <summary>
/// Per-field tolerance for a loaded configuration: each invalid field falls back to its
/// default independently, so a single bad value never discards the whole config.
/// </summary>
public static class ConfigValidator
{
    /// <summary>
    /// Returns a normalized copy of <paramref name="config"/>. Reminder minutes are normalized
    /// (dedup/sort/range/cap), an out-of-range break duration falls back to the default, and an
    /// unsupported language falls back to "en". A null input yields full defaults.
    /// </summary>
    public static BreakMateConfig Normalize(BreakMateConfig? config)
    {
        if (config is null)
        {
            return ConfigDefaults.Create();
        }

        return new BreakMateConfig
        {
            ReminderMinutes = ReminderMinuteSet.Normalize(config.ReminderMinutes),
            BreakDurationMinutes = NormalizeBreakDuration(config.BreakDurationMinutes),
            SkipRequiresDoubleConfirm = config.SkipRequiresDoubleConfirm,
            Language = NormalizeLanguage(config.Language),
            StartWithWindows = config.StartWithWindows,
        };
    }

    private static int NormalizeBreakDuration(int value) =>
        ConfigDefaults.AllowedBreakDurations.Contains(value)
            ? value
            : ConfigDefaults.BreakDurationMinutes;

    private static string NormalizeLanguage(string? value) =>
        LanguageCodes.IsSupported(value) ? value! : LanguageCodes.Default;
}
