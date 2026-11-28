using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IExerciseRepository : IRepository<Exercise>
{
    Task<Exercise?> GetExerciseWithRubricAsync(long exerciseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> GetExercisesByTopicAsync(long topicId, CancellationToken cancellationToken = default);
    Task<ExerciseAttempt?> GetAttemptWithAssessmentsAsync(long attemptId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsByExerciseAsync(
        long userId,
        long exerciseId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsByTopicAsync(
        long userId,
        long topicId,
        CancellationToken cancellationToken = default);
    Task<ExerciseAttempt> SaveAttemptAsync(ExerciseAttempt attempt, CancellationToken cancellationToken = default);
    Task<ExerciseAssessment> SaveAssessmentAsync(ExerciseAssessment assessment, CancellationToken cancellationToken = default);
}
