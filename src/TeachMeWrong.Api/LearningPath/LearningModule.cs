using System.Globalization;

namespace TeachMeWrong.Api.LearningPath;

public sealed class LearningModule
{
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public Dictionary<string, string> TitleTranslations { get; set; } = [];
    public List<LearningTopic> Topics { get; set; } = [];

    public string GetLocalizedTitle(string sourceLanguage, CultureInfo culture) =>
        LearningPathLocalization.Resolve(Title, sourceLanguage, TitleTranslations, culture);
}
