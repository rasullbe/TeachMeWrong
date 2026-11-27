using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class ProjectRequirementCreateDto
{
    [Range(1, long.MaxValue)]
    public long LearningProjectId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    public bool IsCritical { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
