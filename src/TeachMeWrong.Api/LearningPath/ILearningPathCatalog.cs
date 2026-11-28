namespace TeachMeWrong.Api.LearningPath;

public interface ILearningPathCatalog
{
    IReadOnlyList<LearningPath> GetAll(string? locale = null);
    LearningPath? FindById(string id, string? locale = null);
    LearningTopic? FindTopic(string learningPathId, int topicOrder, string? locale = null);
}
