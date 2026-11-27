using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class AssessmentFindingCreateDto
{
    [Range(1, long.MaxValue)]
    public long ExerciseAssessmentId { get; set; }

    public FindingSeverity Severity { get; set; }

    [Required, MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? Evidence { get; set; }
}
