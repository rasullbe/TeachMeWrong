namespace TeachMeWrong.Api.DTOs.GetDto;

public class FinalProjectEvaluationGetDto
{
    public long FinalProjectEvaluationId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public long? FinalEvaluatorPromptVersionId { get; set; }
    public decimal OverallScore { get; set; }
    public bool Passed { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset EvaluatedAt { get; set; }
}
