namespace TeachMeWrong.Api.Dtos;

public class LeaderboardEntryDto
{
    public long UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int TotalExperience { get; set; }
    public int AchievementsCount { get; set; }
    public int TopicsCompleted { get; set; }
}
