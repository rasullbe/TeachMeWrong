using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class RubricCreateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public AssessmentTargetType TargetType { get; set; }
}
