using TeachMeWrong.Api.Localization;

namespace TeachMeWrong.Api.LearningPath;

/// <summary>
/// Authoritative curriculum locales. Every learning path must have one complete
/// physical JSON file per locale; unsupported values fall back to Russian.
/// </summary>
public static class LearningPathLocalization
{
    public static readonly IReadOnlyList<string> SupportedLanguages = ["ru", "en", "uz"];

    public static string Normalize(string? locale) => RequestLocale.FromHeader(locale);
}
