using BreakMate.Core.Configuration;
using Xunit;

namespace BreakMate.Tests.Configuration;

public class ConfigValidatorTests
{
    [Fact] // AC-C4: per-field tolerance keeps valid fields, defaults only the bad one
    public void Normalize_InvalidBreakDuration_FallsBackToDefault_KeepingOtherFields()
    {
        var input = new BreakMateConfig
        {
            ReminderMinutes = new[] { 10, 40 },
            BreakDurationMinutes = 7, // invalid
            SkipRequiresDoubleConfirm = false,
            Language = "zh",
            StartWithWindows = false,
        };

        var result = ConfigValidator.Normalize(input);

        Assert.Equal(ConfigDefaults.BreakDurationMinutes, result.BreakDurationMinutes);
        Assert.Equal(new[] { 10, 40 }, result.ReminderMinutes);
        Assert.False(result.SkipRequiresDoubleConfirm);
        Assert.Equal("zh", result.Language);
        Assert.False(result.StartWithWindows);
    }

    [Theory] // AC-C5: language fallback
    [InlineData("fr")]
    [InlineData("")]
    [InlineData(null)]
    public void Normalize_InvalidLanguage_FallsBackToEn(string? language)
    {
        var input = new BreakMateConfig { Language = language! };

        var result = ConfigValidator.Normalize(input);

        Assert.Equal("en", result.Language);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("zh")]
    public void Normalize_ValidLanguage_Preserved(string language)
    {
        var input = new BreakMateConfig { Language = language };

        var result = ConfigValidator.Normalize(input);

        Assert.Equal(language, result.Language);
    }

    [Fact]
    public void Normalize_Null_YieldsDefaults()
    {
        var result = ConfigValidator.Normalize(null);

        Assert.Equal(ConfigDefaults.ReminderMinutes, result.ReminderMinutes);
        Assert.Equal(ConfigDefaults.BreakDurationMinutes, result.BreakDurationMinutes);
        Assert.Equal(ConfigDefaults.SkipRequiresDoubleConfirm, result.SkipRequiresDoubleConfirm);
        Assert.Equal(ConfigDefaults.Language, result.Language);
        Assert.Equal(ConfigDefaults.StartWithWindows, result.StartWithWindows);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(20)]
    [InlineData(30)]
    public void Normalize_AllowedBreakDurations_Preserved(int minutes)
    {
        var input = new BreakMateConfig { BreakDurationMinutes = minutes };

        var result = ConfigValidator.Normalize(input);

        Assert.Equal(minutes, result.BreakDurationMinutes);
    }
}
