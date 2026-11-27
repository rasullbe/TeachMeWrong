using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ExerciseAssessmentUpdateDto
{
    [Range(0, 1000)]
    public decimal Score { get; set; }

    public bool Passed { get; set; }

    [Required, MaxLength(5000)]
    public string Feedback { get; set; } = string.Empty;
}
