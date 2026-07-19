namespace BreakMate.Core.Configuration;

/// <summary>
/// Persisted user configuration; the property names double as the on-disk JSON keys.
/// </summary>
public sealed class BreakMateConfig
{
    /// <summary>Minutes-of-the-hour at which a reminder fires. Default [25, 55].</summary>
    public IReadOnlyList<int> ReminderMinutes { get; init; } = Array.Empty<int>();

    /// <summary>Break countdown length in minutes. One of 5/10/15/20/30. Default 5.</summary>
    public int BreakDurationMinutes { get; init; }

    /// <summary>Whether skipping a break requires two consecutive confirmations. Default true.</summary>
    public bool SkipRequiresDoubleConfirm { get; init; }

    /// <summary>UI language code, "en" or "zh". Default "en".</summary>
    public string Language { get; init; } = LanguageCodes.Default;

    /// <summary>Whether the app launches with Windows. Default true.</summary>
    public bool StartWithWindows { get; init; }
}
