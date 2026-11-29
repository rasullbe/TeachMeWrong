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

    [GeneratedRegex(
        @"(?im)^[ \t]{0,3}#{1,6}[ \t]*(?:(?:what comes next|next(?:\s+(?:topic|lesson|section|step|steps))?|following topic|upcoming topics?|future topics?|keyingi\s+(?:mavzu|dars|qadam)|kelgusi\s+(?:mavzu|dars)|navbatdagi\s+(?:mavzu|dars)|следующ(?:ая|ий|ие)\s+(?:тема|урок|раздел|шаг)|будущ(?:ая|ий|ие)\s+(?:тема|урок|раздел))[^\r\n]*)(?:\r?\n(?!(?:#{1,6}[ \t]|\z)).*)*",
        RegexOptions.CultureInvariant)]
    private static partial Regex FutureTopicHeading();

    [GeneratedRegex(
        @"(?im)^[^\r\n]*(?:(?:next|following|later|upcoming|future)\s+(?:topic|lesson|section|step)\b|what comes next\b|(?:keyingi|kelgusi|navbatdagi)\s+(?:mavzu|dars|qadam)\b|keyinchalik\s+(?:o'rganamiz|ko'rib\s+chiqamiz)\b|следующ(?:ая|ий|ие)\s+(?:тема|урок|раздел|шаг)\b|будущ(?:ая|ий|ие)\s+(?:тема|урок|раздел)\b)[^\r\n]*(?:\r?\n)?",
        RegexOptions.CultureInvariant)]
    private static partial Regex FutureTopicLine();

    public static string Normalize(string text, string locale)
    {
        var normalized = StripFutureTopicText(text).Replace('\u2014', '-').Trim();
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

    /// <summary>
    /// Removes provider-written previews of later curriculum topics. AI context never contains
    /// later topic titles; this guard also catches generic "what comes next" sections.
    /// </summary>
    public static string StripFutureTopicText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        var withoutHeadings = FutureTopicHeading().Replace(text, string.Empty);
        return FutureTopicLine().Replace(withoutHeadings, string.Empty).Trim();
    }
}
