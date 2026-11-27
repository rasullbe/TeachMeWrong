using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class FinalProjectEvaluation
{
    public long FinalProjectEvaluationId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public long? FinalEvaluatorPromptVersionId { get; set; }
    public decimal OverallScore { get; set; }
    public bool Passed { get; set; }

    [Required]
    public string Summary { get; set; } = string.Empty;

    public DateTimeOffset EvaluatedAt { get; set; }
    public ProjectSubmission? ProjectSubmission { get; set; }
    public AiPromptVersion? FinalEvaluatorPromptVersion { get; set; }
    public ICollection<FinalCriterionResult> CriterionResults { get; set; } = new List<FinalCriterionResult>();
}
