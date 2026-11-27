using System.Globalization;

namespace TeachMeWrong.Api.LearningPath;

public sealed class LearningPath
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, string> NameTranslations { get; set; } = [];
    public string Area { get; set; } = string.Empty;
    public string ProgrammingLanguage { get; set; } = string.Empty;
    public string ContentLanguage { get; set; } = string.Empty;
    public string LanguageVersion { get; set; } = string.Empty;
    public List<string> TechnologyStack { get; set; } = [];
    public int Version { get; set; }
    public List<string> ContentPolicy { get; set; } = [];
    public List<LearningModule> Modules { get; set; } = [];

    public string GetLocalizedName(CultureInfo culture) =>
        LearningPathLocalization.Resolve(Name, ContentLanguage, NameTranslations, culture);
}
