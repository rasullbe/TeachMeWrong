namespace TeachMeWrong.Api.LearningPath;

public sealed class LearningModule
{
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<LearningTopic> Topics { get; set; } = [];
}
