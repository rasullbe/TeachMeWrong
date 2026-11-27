using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class Achievement
{
    public long AchievementId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? IconKey { get; set; }
    public int ExperienceReward { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<UserAchievement> Users { get; set; } = new List<UserAchievement>();
}
