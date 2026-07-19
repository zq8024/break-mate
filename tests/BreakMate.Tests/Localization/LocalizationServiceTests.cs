using BreakMate.Core.Localization;
using Xunit;

namespace BreakMate.Tests.Localization;

public class LocalizationServiceTests
{
    private static LocalizationService Build(string initial)
    {
        var bundles = new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["en"] = new Dictionary<string, string> { ["greet"] = "Hello", ["only.en"] = "EnOnly" },
            ["zh"] = new Dictionary<string, string> { ["greet"] = "你好" },
        };
        return new LocalizationService(bundles, initial);
    }

    [Fact] // AC-L1: switching raises the event and returns new strings
    public void SetLanguage_RaisesEvent_AndReturnsNewStrings()
    {
        var service = Build("en");
        var raised = 0;
        service.LanguageChanged += (_, _) => raised++;

        Assert.Equal("Hello", service["greet"]);

        service.SetLanguage("zh");

        Assert.Equal(1, raised);
        Assert.Equal("zh", service.CurrentLanguage);
        Assert.Equal("你好", service["greet"]);
    }

    [Fact]
    public void SetLanguage_SameLanguage_DoesNotRaise()
    {
        var service = Build("en");
        var raised = 0;
        service.LanguageChanged += (_, _) => raised++;

        service.SetLanguage("en");

        Assert.Equal(0, raised);
    }

    [Theory] // AC-L3: invalid language falls back to en
    [InlineData("fr")]
    [InlineData("")]
    [InlineData("de-DE")]
    public void Constructor_InvalidLanguage_FallsBackToEn(string language)
    {
        var service = Build(language);

        Assert.Equal("en", service.CurrentLanguage);
    }

    [Fact] // missing key falls back to English then to the key itself
    public void Indexer_MissingKey_FallsBackToEnglishThenKey()
    {
        var service = Build("zh");

        Assert.Equal("EnOnly", service["only.en"]); // present only in en
        Assert.Equal("does.not.exist", service["does.not.exist"]); // returns the key
    }

    [Fact]
    public void Format_AppliesArguments()
    {
        var bundles = new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["en"] = new Dictionary<string, string> { ["r"] = "{0} left" },
        };
        var service = new LocalizationService(bundles, "en");

        Assert.Equal("5:00 left", service.Format("r", "5:00"));
    }
}
