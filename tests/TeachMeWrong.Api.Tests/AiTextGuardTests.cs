using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AiTextGuardTests
{
    [Fact]
    public void Normalize_ReplacesEmDash()
    {
        var result = AiTextGuard.Normalize("First part — second part.", "en");

        Assert.Equal("First part - second part.", result);
    }

    [Fact]
    public void Normalize_RejectsChineseText()
    {
        Assert.Throws<InvalidOperationException>(() => AiTextGuard.Normalize("说明", "ru"));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("uz")]
    public void Normalize_RejectsCyrillicOutsideRussian(string locale)
    {
        Assert.Throws<InvalidOperationException>(() => AiTextGuard.Normalize("Привет", locale));
    }

    [Fact]
    public void Normalize_AllowsRussianTextInRussianLocale()
    {
        Assert.Equal("Привет", AiTextGuard.Normalize("Привет", "ru"));
    }
}
