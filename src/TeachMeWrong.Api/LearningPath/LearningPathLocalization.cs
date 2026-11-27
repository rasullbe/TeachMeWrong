using System.Globalization;

namespace TeachMeWrong.Api.LearningPath;

public static class LearningPathLocalization
{
    public static string Resolve(
        string sourceText,
        string sourceLanguage,
        IReadOnlyDictionary<string, string> translations,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        var translation = Find(translations, culture.Name)
            ?? Find(translations, culture.TwoLetterISOLanguageName)
            ?? Find(translations, sourceLanguage);

        return string.IsNullOrWhiteSpace(translation) ? sourceText : translation;
    }

    private static string? Find(IReadOnlyDictionary<string, string> translations, string languageCode)
    {
        foreach (var translation in translations)
        {
            if (string.Equals(translation.Key, languageCode, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(translation.Value))
            {
                return translation.Value;
            }
        }

        return null;
    }
}
