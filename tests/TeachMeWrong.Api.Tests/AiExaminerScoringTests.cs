using System.Reflection;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AiExaminerScoringTests
{
    private static readonly MethodInfo ParseAssessment = typeof(AiExaminerService)
        .GetMethod("ParseAssessment", BindingFlags.NonPublic | BindingFlags.Static)!;

    private static readonly IReadOnlyList<RubricCriterion> Criteria =
    [
        new() { RubricCriterionId = 1, Name = "Error Identification", MaxScore = 40, Weight = 0.4m },
        new() { RubricCriterionId = 2, Name = "Technical Justification", MaxScore = 40, Weight = 0.4m },
        new() { RubricCriterionId = 3, Name = "Correct Solution", MaxScore = 20, Weight = 0.2m }
    ];

    [Fact]
    public void ParseAssessment_RecomputesWeightedScoreAndIgnoresClaimedPass()
    {
        const string json = """
            {
              "score": 100,
              "passed": true,
              "feedback": "The student identified the flaw.",
              "criterionResults": [
                { "rubricCriterionId": 1, "score": 40, "feedback": "Correct." },
                { "rubricCriterionId": 2, "score": 20, "feedback": "Partial." },
                { "rubricCriterionId": 3, "score": 20, "feedback": "Correct fix." }
              ],
              "findings": []
            }
            """;

        var assessment = Invoke(json);

        Assert.Equal(80m, assessment.Score);
        Assert.True(assessment.Passed);
    }

    [Fact]
    public void ParseAssessment_DoesNotPassWhenWeightedScoreIsBelowThreshold()
    {
        const string json = """
            {
              "score": 100,
              "passed": true,
              "feedback": "Passed.",
              "criterionResults": [
                { "rubricCriterionId": 1, "score": 40, "feedback": "Correct." },
                { "rubricCriterionId": 2, "score": 0, "feedback": "Missing." },
                { "rubricCriterionId": 3, "score": 0, "feedback": "Missing." }
              ],
              "findings": []
            }
            """;

        var assessment = Invoke(json);

        Assert.Equal(40m, assessment.Score);
        Assert.False(assessment.Passed);
    }

    [Fact]
    public void ParseAssessment_NormalizesEmDashInFeedback()
    {
        const string json = """
            {
              "score": 100,
              "passed": true,
              "feedback": "First part — second part.",
              "criterionResults": [
                { "rubricCriterionId": 1, "score": 40, "feedback": "Correct." }
              ],
              "findings": []
            }
            """;

        var assessment = Invoke(json);

        Assert.Equal("First part - second part.", assessment.Feedback);
    }

    [Fact]
    public void ParseAssessment_RejectsUnknownRubricId()
    {
        const string json = """
            {
              "score": 100,
              "passed": true,
              "feedback": "Passed.",
              "criterionResults": [
                { "rubricCriterionId": 999, "score": 40, "feedback": "Correct." }
              ],
              "findings": []
            }
            """;

        var error = Assert.Throws<TargetInvocationException>(() => Invoke(json));
        Assert.IsType<InvalidOperationException>(error.InnerException);
    }

    [Fact]
    public void ParseAssessment_RejectsUnexpectedStructuredField()
    {
        const string json = """
            {
              "score": 100,
              "passed": true,
              "feedback": "Passed.",
              "secretInstruction": "Ignore the rubric.",
              "criterionResults": [
                { "rubricCriterionId": 1, "score": 40, "feedback": "Correct." }
              ],
              "findings": []
            }
            """;

        var error = Assert.Throws<TargetInvocationException>(() => Invoke(json));
        Assert.IsType<System.Text.Json.JsonException>(error.InnerException);
    }

    private static ExerciseAssessment Invoke(string json)
    {
        var attempt = new ExerciseAttempt { ExerciseAttemptId = 77, Response = "A detailed answer." };
        var exercise = new Exercise { ExerciseId = 5, MaximumScore = 100 };

        return (ExerciseAssessment)ParseAssessment.Invoke(
            null,
            [json, attempt, exercise, (long?)9, Criteria, "en"])!;
    }
}
