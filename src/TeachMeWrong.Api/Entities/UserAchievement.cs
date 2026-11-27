namespace TeachMeWrong.Api.Entities;

public class UserAchievement
{
    public long UserAchievementId { get; set; }
    public long UserId { get; set; }
    public long AchievementId { get; set; }
    public DateTimeOffset EarnedAt { get; set; }
    public User? User { get; set; }
    public Achievement? Achievement { get; set; }
}
