namespace TeachMeWrong.Api.Localization;

/// <summary>
/// Resolves the authoritative content locale from Accept-Language.
/// Supported application locales are ru, uz and en.
/// </summary>
public static class RequestLocale
{
    public const string Default = "ru";

    private static readonly string[] Supported = ["ru", "uz", "en"];

    public static string FromHeader(string? header)
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            return Default;
        }

        foreach (var entry in header.Split(','))
        {
            var language = entry.Split(';')[0].Trim().ToLowerInvariant();
            if (language.Length < 2)
            {
                continue;
            }

            var baseLanguage = language.Split('-')[0];
            if (Supported.Contains(baseLanguage, StringComparer.Ordinal))
            {
                return baseLanguage;
            }
        }

        return Default;
    }
}
