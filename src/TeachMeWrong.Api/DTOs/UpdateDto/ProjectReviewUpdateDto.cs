using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ProjectReviewUpdateDto
{
    public ReviewStatus Status { get; set; }

    [Range(0, 1000)]
    public decimal? Score { get; set; }

    [Required, MaxLength(10000)]
    public string Summary { get; set; } = string.Empty;

    public DateTimeOffset? CompletedAt { get; set; }
}
