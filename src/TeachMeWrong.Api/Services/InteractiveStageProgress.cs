using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// A topic is mastered only after every interactive stage has a passing assessment.
/// Lesson explanation stages deliberately never produce assessments.
/// </summary>
public static class InteractiveStageProgress
{
    private static readonly HashSet<ExerciseType> RequiredStages =
    [
        ExerciseType.Coding,
        ExerciseType.ErrorDetection,
        ExerciseType.ExplainError
    ];

    public static bool AllStagesPassed(
        IEnumerable<Exercise> exercises,
        IEnumerable<ExerciseAttempt> attempts,
        long currentExerciseId,
        bool currentPassed)
    {
        var published = exercises.Where(exercise => exercise.IsPublished).ToList();
        if (RequiredStages.Any(type => published.All(exercise => exercise.Type != type)))
        {
            return false;
        }

        var passedExerciseIds = attempts
            .Where(attempt => attempt.Assessments.Any(assessment => assessment.Passed))
            .Select(attempt => attempt.ExerciseId)
            .ToHashSet();

        if (currentPassed)
        {
            passedExerciseIds.Add(currentExerciseId);
        }

        return RequiredStages.All(type => published
            .Where(exercise => exercise.Type == type)
            .Any(exercise => passedExerciseIds.Contains(exercise.ExerciseId)));
    }
}
