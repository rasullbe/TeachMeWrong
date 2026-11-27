namespace TeachMeWrong.Api.DTOs.GetDto;

public class AchievementGetDto
{
    public long AchievementId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconKey { get; set; }
    public int ExperienceReward { get; set; }
    public bool IsActive { get; set; }
}
