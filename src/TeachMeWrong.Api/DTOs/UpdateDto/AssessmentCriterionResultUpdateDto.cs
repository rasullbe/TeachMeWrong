using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AssessmentCriterionResultUpdateDto
{
    [Range(0, 1000)]
    public decimal Score { get; set; }

    [Required, MaxLength(2000)]
    public string Feedback { get; set; } = string.Empty;
}
