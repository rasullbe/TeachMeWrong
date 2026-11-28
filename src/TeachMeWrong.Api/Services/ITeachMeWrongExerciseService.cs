using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface ITeachMeWrongExerciseService
{
    Task<IReadOnlyList<Exercise>> GetExercisesByTopicAsync(long topicId, CancellationToken cancellationToken = default);
    Task<Exercise> GetExerciseByIdAsync(long exerciseId, CancellationToken cancellationToken = default);
    Task<ExerciseAttempt> SubmitAttemptAsync(long exerciseId, long userId, string response, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsAsync(long userId, long exerciseId, CancellationToken cancellationToken = default);
}
