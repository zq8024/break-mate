using BreakMate.Core.Localization;
using Xunit;

namespace BreakMate.Tests.Localization;

public class LocalizationBundleTests
{
    [Theory] // AC-L2 support: every declared key resolves (no hard-coded gaps) in each language
    [InlineData("en")]
    [InlineData("zh")]
    public void EmbeddedBundles_DefineEveryStringKey(string language)
    {
        var service = LocalizationFactory.Create(language);

        foreach (var key in StringKeys.All)
        {
            var value = service[key];
            Assert.False(string.IsNullOrWhiteSpace(value), $"Missing/empty '{key}' for '{language}'");
            Assert.NotEqual(key, value); // the key itself would mean it was not translated
        }
    }

    [Fact]
    public void EmbeddedFactory_SwitchesBetweenEnAndZh()
    {
        var service = LocalizationFactory.Create("en");
        Assert.Equal("Settings", service[StringKeys.TraySettings]);

        service.SetLanguage("zh");
        Assert.Equal("设置", service[StringKeys.TraySettings]);
    }

    [Fact] // AC-L3 through the real factory
    public void EmbeddedFactory_InvalidLanguage_FallsBackToEn()
    {
        var service = LocalizationFactory.Create("xx");

        Assert.Equal("en", service.CurrentLanguage);
    }
}
