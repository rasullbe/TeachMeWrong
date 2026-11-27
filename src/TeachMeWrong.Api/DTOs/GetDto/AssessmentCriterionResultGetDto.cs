namespace TeachMeWrong.Api.DTOs.GetDto;

public class AssessmentCriterionResultGetDto
{
    public long AssessmentCriterionResultId { get; set; }
    public long ExerciseAssessmentId { get; set; }
    public long RubricCriterionId { get; set; }
    public decimal Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
}
