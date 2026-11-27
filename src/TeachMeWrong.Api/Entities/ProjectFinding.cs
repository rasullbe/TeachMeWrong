using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class ProjectFinding
{
    public long ProjectFindingId { get; set; }
    public long ProjectReviewId { get; set; }
    public long? RubricCriterionId { get; set; }
    public FindingSeverity Severity { get; set; }
    public bool IsConfirmed { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? Evidence { get; set; }
    public string? FilePath { get; set; }
    public int? StartLine { get; set; }
    public int? EndLine { get; set; }
    public ProjectReview? ProjectReview { get; set; }
    public RubricCriterion? RubricCriterion { get; set; }
}
