using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AiEducationalContextTests
{
    private static readonly ILearningPathCatalog Catalog =
        new LearningPathCatalog(Path.Combine(AppContext.BaseDirectory, "LearningPath"));

    [Theory]
    [InlineData("en", "Write all educational text in English.")]
    [InlineData("uz", "Write all educational text in natural Uzbek.")]
    [InlineData("ru", "Write all educational text in Russian.")]
    [InlineData("fr", "Write all educational text in Russian.")]
    public void LanguageDirective_UsesApplicationLocale(string locale, string expected) =>
        Assert.Contains(expected, AiEducationalContext.LanguageDirective(locale));

    [Fact]
    public void FallbackNotice_NeverClaimsSuccessfulAiVerification()
    {
        foreach (var locale in new[] { "ru", "uz", "en" })
        {
            var notice = AiEducationalContext.FallbackNotice(locale);
            Assert.False(string.IsNullOrWhiteSpace(notice));
            Assert.DoesNotContain("—", notice);
        }
    }

    [Fact]
    public void Build_IncludesOfficialCurriculumContextAndStudentEvidence()
    {
        var russianPath = Catalog.GetAll("ru").First();
        var path = Catalog.FindById(russianPath.Id, "uz")!;
        var module = path.Modules[0];
        var currentCatalogTopic = module.Topics[1];
        var previousCatalogTopic = module.Topics[0];
        var futureCatalogTopic = module.Topics[2];

        var prerequisite = new Topic { TopicId = 10, Title = previousCatalogTopic.Title };
        var topic = new Topic
        {
            TopicId = 11,
            Title = currentCatalogTopic.Title,
            Order = currentCatalogTopic.Order,
            LearningPathId = path.Id,
            LearningPathTopicOrder = currentCatalogTopic.Order,
            CourseModule = new CourseModule
            {
                Title = module.Title,
                LanguageTrack = new LanguageTrack { Name = russianPath.Name }
            }
        };
        topic.Prerequisites.Add(new TopicPrerequisite { PrerequisiteTopic = prerequisite });
        topic.Objectives.Add(new TopicObjective { Description = "Explain the official topic scope." });
        topic.Exercises.Add(new Exercise { Title = "Challenge", Prompt = "Find the mistake." });

        var progress = new List<TopicProgress>
        {
            new()
            {
                TopicId = prerequisite.TopicId,
                Topic = prerequisite,
                Status = LearningProgressStatus.Mastered,
                MasteryScore = 95
            }
        };

        var context = AiEducationalContext.Build(
            Catalog,
            topic,
            progress,
            ["Incorrect claim from a previous attempt"],
            "uz");

        Assert.Contains("Write all educational text in natural Uzbek.", context);
        Assert.Contains(path.Name, context);
        Assert.Contains(path.Id, context);
        Assert.Contains(path.ContentPolicy[0], context);
        Assert.Contains(path.LanguageVersion, context);
        Assert.Contains(path.TechnologyStack[0], context);
        Assert.Contains(module.Title, context);
        Assert.Contains(currentCatalogTopic.Title, context);
        Assert.Contains(previousCatalogTopic.Title, context);
        Assert.Contains("Explain the official topic scope.", context);
        Assert.Contains(prerequisite.Title, context);
        Assert.Contains("Incorrect claim from a previous attempt", context);
        Assert.Contains("Challenge: Find the mistake.", context);
        Assert.DoesNotContain(futureCatalogTopic.Title, context);
        Assert.DoesNotContain("Future topics", context);
    }

    [Fact]
    public void Build_UsesLocalizedCurriculumTitlesForSelectedLocale()
    {
        var russianPath = Catalog.GetAll("ru").First();
        var russianTopic = russianPath.Modules[0].Topics[0];
        var topic = new Topic
        {
            TopicId = 1,
            Title = russianTopic.Title,
            LearningPathId = russianPath.Id,
            LearningPathTopicOrder = russianTopic.Order
        };

        var english = AiEducationalContext.Build(Catalog, topic, [], [], "en");
        var russian = AiEducationalContext.Build(Catalog, topic, [], [], "ru");
        var uzbek = AiEducationalContext.Build(Catalog, topic, [], [], "uz");

        Assert.Contains(Catalog.FindById(russianPath.Id, "en")!.Name, english);
        Assert.Contains(russianPath.Name, russian);
        Assert.Contains(Catalog.FindById(russianPath.Id, "uz")!.Name, uzbek);
        Assert.Contains(Catalog.FindTopic(russianPath.Id, russianTopic.Order, "uz")!.Title, uzbek);
        Assert.DoesNotContain(Catalog.FindTopic(russianPath.Id, russianTopic.Order, "uz")!.Title, russian);
    }

    [Theory]
    [InlineData("en", "en")]
    [InlineData("uz", "uz")]
    [InlineData("ru", "ru")]
    [InlineData("fr", "ru")]
    public void LocalizedTopicTitle_UsesSelectedLocale(string locale, string expectedLocale)
    {
        var path = Catalog.GetAll("ru").First();
        var catalogTopic = path.Modules[0].Topics[0];
        var topic = new Topic
        {
            TopicId = 1,
            Title = catalogTopic.Title,
            LearningPathId = path.Id,
            LearningPathTopicOrder = catalogTopic.Order
        };

        var expected = Catalog.FindTopic(path.Id, catalogTopic.Order, expectedLocale)!.Title;

        Assert.Equal(expected, AiEducationalContext.LocalizedTopicTitle(Catalog, topic, locale));
    }

    [Fact]
    public void Build_IncludesTaughtLessonContentForExaminer()
    {
        var path = Catalog.GetAll("ru").First();
        var catalogTopic = path.Modules[0].Topics[0];
        var topic = new Topic
        {
            TopicId = 1,
            Title = catalogTopic.Title,
            LearningPathId = path.Id,
            LearningPathTopicOrder = catalogTopic.Order
        };

        var context = AiEducationalContext.Build(
            Catalog,
            topic,
            [],
            [],
            "en",
            "Taught example: a short function with a documented expected result.");

        Assert.Contains(
            "Taught concepts, examples and explanations from the current lesson:",
            context);
        Assert.Contains("Taught example: a short function with a documented expected result.", context);
    }

    [Fact]
    public void Build_WithNoApprovedObjectives_DoesNotInventThem()
    {
        var path = Catalog.GetAll("ru").First();
        var catalogTopic = path.Modules[0].Topics[0];
        var topic = new Topic
        {
            TopicId = 1,
            Title = catalogTopic.Title,
            LearningPathId = path.Id,
            LearningPathTopicOrder = catalogTopic.Order
        };

        var context = AiEducationalContext.Build(Catalog, topic, [], [], "en");

        Assert.Contains("No approved objective was supplied", context);
        Assert.DoesNotContain("Master key concepts", context);
    }
}
