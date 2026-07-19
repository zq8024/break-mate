using System.Reflection;
using BreakMate.Core.Configuration;

namespace BreakMate.Core.Localization;

/// <summary>
/// Builds a <see cref="LocalizationService"/> from the JSON bundles embedded in this assembly
/// (<c>Resources/i18n/en.json</c> and <c>zh-Hans.json</c>).
/// </summary>
public static class LocalizationFactory
{
    private static readonly IReadOnlyDictionary<string, string> ResourceByLanguage =
        new Dictionary<string, string>
        {
            [LanguageCodes.English] = "BreakMate.Core.Resources.i18n.en.json",
            [LanguageCodes.Chinese] = "BreakMate.Core.Resources.i18n.zh-Hans.json",
        };

    /// <summary>Creates a localization service starting in <paramref name="initialLanguage"/>.</summary>
    public static LocalizationService Create(string initialLanguage)
    {
        var assembly = typeof(LocalizationFactory).Assembly;
        var bundles = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);

        foreach (var (language, resourceName) in ResourceByLanguage)
        {
            bundles[language] = JsonStringBundle.Parse(ReadResource(assembly, resourceName));
        }

        return new LocalizationService(bundles, initialLanguage);
    }

    private static string ReadResource(Assembly assembly, string resourceName)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded localization resource not found: {resourceName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
