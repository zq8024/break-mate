namespace BreakMate.Core.Configuration;

/// <summary>Supported UI language codes and the default.</summary>
public static class LanguageCodes
{
    public const string English = "en";
    public const string Chinese = "zh";

    /// <summary>Default language when none is set or an invalid value is encountered.</summary>
    public const string Default = English;

    /// <summary>Returns true when <paramref name="code"/> is a supported language code.</summary>
    public static bool IsSupported(string? code) => code is English or Chinese;
}
