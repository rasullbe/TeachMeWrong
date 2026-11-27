using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class AssessmentCriterionResultCreateDto
{
    [Range(1, long.MaxValue)]
    public long ExerciseAssessmentId { get; set; }

    [Range(1, long.MaxValue)]
    public long RubricCriterionId { get; set; }

    [Range(0, 1000)]
    public decimal Score { get; set; }

    [Required, MaxLength(2000)]
    public string Feedback { get; set; } = string.Empty;
}
