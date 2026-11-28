using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class StageMasteryTests
{
    [Fact]
    public void AllStagesPassed_RequiresAllThreeInteractiveTypes()
    {
        var exercises = StageExercises();
        var attempts = new[]
        {
            PassedAttempt(1, 1),
            PassedAttempt(2, 2)
        };

        Assert.True(InteractiveStageProgress.AllStagesPassed(exercises, attempts, 3, true));
        Assert.False(InteractiveStageProgress.AllStagesPassed(exercises, attempts, 3, false));
        Assert.False(InteractiveStageProgress.AllStagesPassed(exercises.Take(2), attempts, 3, true));
    }

    [Fact]
    public async Task TopicMastery_WaitsForAllInteractiveStages()
    {
        var topic = new Topic { TopicId = 1, MasteryThreshold = 80 };
        var repository = new StageProgressRepository(topic);
        var service = new CurriculumService(
            repository,
            new FakeCurrentUserService(1),
            new FakeUnitOfWork());

        await service.UpdateTopicProgressAsync(1, 1, 90m, allowMastery: false);
        Assert.NotEqual(LearningProgressStatus.Mastered, repository.Progress!.Status);
        Assert.Equal(90m, repository.Progress.MasteryScore);

        await service.UpdateTopicProgressAsync(1, 1, 90m, allowMastery: true);
        Assert.Equal(LearningProgressStatus.Mastered, repository.Progress.Status);
        Assert.NotNull(repository.Progress.MasteredAt);
    }

    private static List<Exercise> StageExercises() =>
    [
        new Exercise { ExerciseId = 1, Type = ExerciseType.Coding, IsPublished = true },
        new Exercise { ExerciseId = 2, Type = ExerciseType.ErrorDetection, IsPublished = true },
        new Exercise { ExerciseId = 3, Type = ExerciseType.ExplainError, IsPublished = true }
    ];

    private static ExerciseAttempt PassedAttempt(long exerciseId, long attemptId) =>
        new()
        {
            ExerciseAttemptId = attemptId,
            ExerciseId = exerciseId,
            UserId = 1,
            Assessments =
            [
                new ExerciseAssessment { Passed = true, Score = 80 }
            ]
        };

    private sealed class StageProgressRepository : ICurriculumRepository
    {
        private readonly Topic _topic;

        public StageProgressRepository(Topic topic) => _topic = topic;

        public TopicProgress? Progress { get; private set; }

        public Task<Topic?> GetTopicByIdAsync(long topicId, CancellationToken cancellationToken = default) =>
            Task.FromResult<Topic?>(_topic);

        public Task<TopicProgress?> GetUserTopicProgressAsync(
            long userId,
            long topicId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Progress);

        public Task SaveTopicProgressAsync(TopicProgress progress, CancellationToken cancellationToken = default)
        {
            Progress = progress;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<LanguageTrack>> GetAllTracksAsync(
            bool includeUnpublished = false,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LanguageTrack>>([]);

        public Task<LanguageTrack?> GetTrackByIdAsync(long trackId, CancellationToken cancellationToken = default) =>
            Task.FromResult<LanguageTrack?>(null);

        public Task<LanguageTrack?> GetTrackByLanguageAsync(
            Languages language,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<LanguageTrack?>(null);

        public Task<CourseModule?> GetModuleByIdAsync(long moduleId, CancellationToken cancellationToken = default) =>
            Task.FromResult<CourseModule?>(null);

        public Task<Topic?> GetTopicWithDetailsAsync(long topicId, CancellationToken cancellationToken = default) =>
            Task.FromResult<Topic?>(null);

        public Task<IReadOnlyList<TopicProgress>> GetUserAllProgressAsync(
            long userId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TopicProgress>>([]);

        public Task SaveTrackAsync(LanguageTrack track, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
