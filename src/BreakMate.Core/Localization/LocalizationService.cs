using BreakMate.Core.Configuration;

namespace BreakMate.Core.Localization;

/// <summary>
/// Dictionary-backed localization. Bundles are keyed by language code; each bundle maps string
/// keys to translated text. A missing key falls back to the English bundle, then to the key
/// itself so a gap is visible but never throws. An unsupported language falls back to "en".
/// </summary>
public sealed class LocalizationService : ILocalizationService
{
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _bundles;

    public LocalizationService(
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> bundles,
        string initialLanguage)
    {
        _bundles = bundles;
        CurrentLanguage = Resolve(initialLanguage);
    }

    public string CurrentLanguage { get; private set; }

    public event EventHandler? LanguageChanged;

    public string this[string key]
    {
        get
        {
            if (_bundles.TryGetValue(CurrentLanguage, out var bundle)
                && bundle.TryGetValue(key, out var value))
            {
                return value;
            }

            if (_bundles.TryGetValue(LanguageCodes.Default, out var fallback)
                && fallback.TryGetValue(key, out var fallbackValue))
            {
                return fallbackValue;
            }

            return key;
        }
    }

    public string Format(string key, params object[] args) => string.Format(this[key], args);

    public void SetLanguage(string language)
    {
        var resolved = Resolve(language);
        if (resolved == CurrentLanguage)
        {
            return;
        }

        CurrentLanguage = resolved;
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    private string Resolve(string language) =>
        LanguageCodes.IsSupported(language) && _bundles.ContainsKey(language)
            ? language
            : LanguageCodes.Default;
}
