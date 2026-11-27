using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class ProjectReviewGetDto
{
    public long ProjectReviewId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public long? PromptVersionId { get; set; }
    public ReviewerType Reviewer { get; set; }
    public int ReviewPass { get; set; }
    public ReviewStatus Status { get; set; }
    public decimal? Score { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}
