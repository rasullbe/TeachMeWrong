using System.Reflection;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Tests;

public class CurriculumStageSeedTests
{
    private static readonly MethodInfo EnsureStageExercises = typeof(DbInitializer)
        .GetMethod("EnsureStageExercises", BindingFlags.NonPublic | BindingFlags.Static)!;

    [Fact]
    public void EnsureStageExercises_CreatesThreeDistinctInteractiveStages()
    {
        var topic = new Topic();

        EnsureStageExercises.Invoke(
            null,
            [
                topic,
                "Variables",
                "Fundamentals",
                "3.14",
                new[] { "Python standard library" },
                4,
                (long?)7
            ]);

        var exercises = topic.Exercises.OrderBy(exercise => exercise.Order).ToList();

        Assert.Equal(3, exercises.Count);
        Assert.Equal(
            [ExerciseType.Coding, ExerciseType.ErrorDetection, ExerciseType.ExplainError],
            exercises.Select(exercise => exercise.Type));
        Assert.Equal([1, 2, 3], exercises.Select(exercise => exercise.Order));
        Assert.All(exercises, exercise =>
        {
            Assert.True(exercise.IsPublished);
            Assert.Equal(7, exercise.RubricId);
            Assert.Contains("Variables", exercise.Prompt);
        });
        Assert.Equal(3, exercises.Select(exercise => exercise.Prompt).Distinct().Count());
    }
}
