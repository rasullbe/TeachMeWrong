using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ProjectRequirementUpdateDto
{
    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    public bool IsCritical { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
