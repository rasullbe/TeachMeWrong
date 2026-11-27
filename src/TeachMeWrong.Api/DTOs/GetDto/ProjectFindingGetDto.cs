using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class ProjectFindingGetDto
{
    public long ProjectFindingId { get; set; }
    public long ProjectReviewId { get; set; }
    public long? RubricCriterionId { get; set; }
    public FindingSeverity Severity { get; set; }
    public bool IsConfirmed { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Evidence { get; set; }
    public string? FilePath { get; set; }
    public int? StartLine { get; set; }
    public int? EndLine { get; set; }
}
