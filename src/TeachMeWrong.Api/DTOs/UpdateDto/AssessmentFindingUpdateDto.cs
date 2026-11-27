using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AssessmentFindingUpdateDto
{
    public FindingSeverity Severity { get; set; }
    public bool IsConfirmed { get; set; }

    [Required, MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? Evidence { get; set; }
}
