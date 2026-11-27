using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class FinalCriterionResult
{
    public long FinalCriterionResultId { get; set; }
    public long FinalProjectEvaluationId { get; set; }
    public long RubricCriterionId { get; set; }
    public decimal Score { get; set; }

    [Required]
    public string Feedback { get; set; } = string.Empty;

    public FinalProjectEvaluation? FinalProjectEvaluation { get; set; }
    public RubricCriterion? RubricCriterion { get; set; }
}
