namespace TeachMeWrong.Api.DTOs.GetDto;

public class UserAchievementGetDto
{
    public long UserAchievementId { get; set; }
    public long UserId { get; set; }
    public long AchievementId { get; set; }
    public DateTimeOffset EarnedAt { get; set; }
}
