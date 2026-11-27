using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class RubricCriterionCreateDto
{
    [Range(1, long.MaxValue)]
    public long RubricId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100)]
    public decimal Weight { get; set; }

    public bool IsCritical { get; set; }
}
