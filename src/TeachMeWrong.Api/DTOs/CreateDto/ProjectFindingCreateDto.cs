using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class ProjectFindingCreateDto
{
    [Range(1, long.MaxValue)]
    public long ProjectReviewId { get; set; }

    public long? RubricCriterionId { get; set; }
    public FindingSeverity Severity { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(5000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(10000)]
    public string? Evidence { get; set; }

    [MaxLength(1000)]
    public string? FilePath { get; set; }

    [Range(1, int.MaxValue)]
    public int? StartLine { get; set; }

    [Range(1, int.MaxValue)]
    public int? EndLine { get; set; }
}
