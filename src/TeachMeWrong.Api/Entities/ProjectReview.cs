using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class ProjectReview
{
    public long ProjectReviewId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public long? PromptVersionId { get; set; }
    public ReviewerType Reviewer { get; set; }
    public int ReviewPass { get; set; } = 1;
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public decimal? Score { get; set; }

    [Required]
    public string Summary { get; set; } = string.Empty;

    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public ProjectSubmission? ProjectSubmission { get; set; }
    public AiPromptVersion? PromptVersion { get; set; }
    public ICollection<ProjectFinding> Findings { get; set; } = new List<ProjectFinding>();
}
