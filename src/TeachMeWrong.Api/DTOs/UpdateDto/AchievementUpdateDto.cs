using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AchievementUpdateDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? IconKey { get; set; }

    [Range(0, int.MaxValue)]
    public int ExperienceReward { get; set; }

    public bool IsActive { get; set; }
}
