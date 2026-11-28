using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class ExerciseLocalizationTests
{
    private static readonly ILearningPathCatalog Catalog =
        new LearningPathCatalog(Path.Combine(AppContext.BaseDirectory, "LearningPath"));

    [Theory]
    [InlineData("ru")]
    [InlineData("en")]
    [InlineData("uz")]
    public void Localize_UsesLocaleTitleAndNeverRequestsFollowingTopics(string locale)
    {
        var sourcePath = Catalog.GetAll("ru").First();
        var sourceTopic = sourcePath.Modules[0].Topics[0];
        var localizedTopic = Catalog.FindTopic(sourcePath.Id, sourceTopic.Order, locale)!;

        var topic = new Topic
        {
            LearningPathId = sourcePath.Id,
            LearningPathTopicOrder = sourceTopic.Order,
            Title = sourceTopic.Title
        };
        var exercise = new Exercise
        {
            TopicId = 1,
            Order = 3,
            Type = ExerciseType.ExplainError,
            Title = "Knowledge check",
            Prompt = "Without relying on memorized wording, explain the legacy topic. State where this topic ends and the next topic begins."
        };

        var result = ExerciseLocalization.Localize(exercise, topic, Catalog, locale);

        Assert.Contains(localizedTopic.Title, result.Title, StringComparison.Ordinal);
        Assert.Contains(localizedTopic.Title, result.Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("legacy topic", result.Prompt, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("next topic", result.Prompt, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("keyingi mavzuni tushuntiring", result.Prompt, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("следующая", result.Prompt, StringComparison.OrdinalIgnoreCase);

        var expectedBoundaryPhrase = locale switch
        {
            "en" => "precise boundary",
            "uz" => "aniq chegara",
            _ => "точную границу"
        };
        Assert.Contains(expectedBoundaryPhrase, result.Prompt, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Localize_KeepsAuthoredExercisesUntouched()
    {
        var topic = new Topic
        {
            LearningPathId = Catalog.GetAll("ru").First().Id,
            LearningPathTopicOrder = 1
        };
        var exercise = new Exercise
        {
            TopicId = 1,
            Title = "Authored challenge",
            Prompt = "Custom prompt written by an editor.",
            Type = ExerciseType.Coding
        };

        var result = ExerciseLocalization.Localize(exercise, topic, Catalog, "uz");

        Assert.Same(exercise, result);
    }
}
