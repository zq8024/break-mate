using BreakMate.Core.Formatting;
using Xunit;

namespace BreakMate.Tests.Formatting;

public class TrayFormatTests
{
    [Theory]
    [InlineData(30, "30 min")]
    [InlineData(59, "59 min")]
    [InlineData(60, "1:00")]
    [InlineData(90, "1:30")]
    [InlineData(300, "5:00")]
    public void RemainingCompact_FormatsByMagnitude(int minutes, string expected)
    {
        Assert.Equal(expected, TrayFormat.RemainingCompact(TimeSpan.FromMinutes(minutes)));
    }

    [Fact]
    public void RemainingCompact_RoundsUpToWholeMinutes()
    {
        Assert.Equal("5 min", TrayFormat.RemainingCompact(TimeSpan.FromSeconds(4 * 60 + 1)));
    }

    [Fact]
    public void ClampTooltip_ShortText_Unchanged()
    {
        Assert.Equal("hello", TrayFormat.ClampTooltip("hello"));
    }

    [Fact]
    public void ClampTooltip_LongText_TruncatedToLimit()
    {
        var text = new string('x', 100);

        var result = TrayFormat.ClampTooltip(text);

        Assert.Equal(TrayFormat.MaxTooltipLength, result.Length);
    }
}
