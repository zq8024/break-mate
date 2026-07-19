namespace BreakMate.Core.Localization;

/// <summary>
/// Provides localized strings and raises <see cref="LanguageChanged"/> when the language switches,
/// so open windows and the tray can refresh live without a restart.
/// </summary>
public interface ILocalizationService
{
    /// <summary>Current language code ("en" or "zh").</summary>
    string CurrentLanguage { get; }

    /// <summary>Raised after the language changes.</summary>
    event EventHandler? LanguageChanged;

    /// <summary>Returns the localized string for <paramref name="key"/> (falls back to English, then the key).</summary>
    string this[string key] { get; }

    /// <summary>Localizes <paramref name="key"/> and applies <see cref="string.Format(string, object?[])"/>.</summary>
    string Format(string key, params object[] args);

    /// <summary>Switches language. Unsupported codes fall back to the default ("en").</summary>
    void SetLanguage(string language);
}
