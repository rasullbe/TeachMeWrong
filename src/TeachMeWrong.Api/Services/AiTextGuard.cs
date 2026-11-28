using System.Text.RegularExpressions;
using TeachMeWrong.Api.Localization;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// Final output guard for AI-generated educational text. The provider prompt is advisory;
/// this check decides whether generated content is safe to persist as a real lesson or assessment.
/// </summary>
public static partial class AiTextGuard
{
    [GeneratedRegex(@"[\u4e00-\u9fff]", RegexOptions.CultureInvariant)]
    private static partial Regex ChineseText();

    [GeneratedRegex(@"[\u0400-\u04FF]", RegexOptions.CultureInvariant)]
    private static partial Regex CyrillicText();

    public static string Normalize(string text, string locale)
    {
        var normalized = text.Replace('\u2014', '-').Trim();
        if (ChineseText().IsMatch(normalized))
        {
            throw new InvalidOperationException("AI output contained Chinese text.");
        }

        // The catalog is authored in Russian. English and Uzbek output must not inherit it.
        if (RequestLocale.FromHeader(locale) != "ru" && CyrillicText().IsMatch(normalized))
        {
            throw new InvalidOperationException("AI output did not follow the requested application language.");
        }

        return normalized;
    }
}
