namespace TeachMeWrong.Api.DTOs.GetDto;

public class FinalCriterionResultGetDto
{
    public long FinalCriterionResultId { get; set; }
    public long FinalProjectEvaluationId { get; set; }
    public long RubricCriterionId { get; set; }
    public decimal Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
}
