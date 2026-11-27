using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class FinalProjectEvaluationCreateDto
{
    [Range(1, long.MaxValue)]
    public long ProjectSubmissionId { get; set; }

    [Range(0, 1000)]
    public decimal OverallScore { get; set; }

    public bool Passed { get; set; }

    [Required, MaxLength(10000)]
    public string Summary { get; set; } = string.Empty;
}
