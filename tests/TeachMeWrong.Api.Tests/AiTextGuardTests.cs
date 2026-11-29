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

    [Theory]
    [InlineData("en", "## Next topic\nWe will cover closures later.", "What is a variable?")]
    [InlineData("uz", "## Keyingi mavzu\nKeyinchalik closurelarni o'rganamiz.", "O'zgaruvchi nima?")]
    [InlineData("ru", "## Следующая тема\nПозже мы изучим замыкания.", "Что такое переменная?")]
    public void Normalize_RemovesProviderWrittenFutureTopicSections(string locale, string futureText, string allowedText)
    {
        var result = AiTextGuard.Normalize($"# Lesson\n\n{allowedText}\n\n{futureText}", locale);

        Assert.Contains(allowedText, result);
        Assert.DoesNotContain("Next topic", result, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Keyingi mavzu", result, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Следующая тема", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void StripFutureTopicText_KeepsCurrentTopicContent()
    {
        const string content = "# Variables\n\nA variable stores a value.\n\n## Practice stage\n\nOpen Practice.";

        Assert.Equal(content, AiTextGuard.StripFutureTopicText(content));
    }
}
