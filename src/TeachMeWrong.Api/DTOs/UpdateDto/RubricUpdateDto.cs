using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class RubricUpdateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public AssessmentTargetType TargetType { get; set; }

    [Range(1, int.MaxValue)]
    public int Version { get; set; }

    public bool IsActive { get; set; }
}
