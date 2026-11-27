using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class AssessmentCriterionResult
{
    public long AssessmentCriterionResultId { get; set; }
    public long ExerciseAssessmentId { get; set; }
    public long RubricCriterionId { get; set; }
    public decimal Score { get; set; }

    [Required]
    public string Feedback { get; set; } = string.Empty;

    public ExerciseAssessment? ExerciseAssessment { get; set; }
    public RubricCriterion? RubricCriterion { get; set; }
}
