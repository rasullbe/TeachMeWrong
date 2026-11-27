using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class ProjectReviewCreateDto
{
    [Range(1, long.MaxValue)]
    public long ProjectSubmissionId { get; set; }

    public long? PromptVersionId { get; set; }
    public ReviewerType Reviewer { get; set; }

    [Range(1, 2)]
    public int ReviewPass { get; set; } = 1;

    [Required, MaxLength(10000)]
    public string Summary { get; set; } = string.Empty;
}
