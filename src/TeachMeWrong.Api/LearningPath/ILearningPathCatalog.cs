namespace TeachMeWrong.Api.LearningPath;

public interface ILearningPathCatalog
{
    IReadOnlyList<LearningPath> GetAll();
    LearningPath? FindById(string id);
    LearningTopic? FindTopic(string learningPathId, int topicOrder);
}
