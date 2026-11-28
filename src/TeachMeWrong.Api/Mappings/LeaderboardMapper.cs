using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Mappings;

public static class LeaderboardMapper
{
    public static LeaderboardEntryDto ToLeaderboardEntryDto(this User user) => new()
    {
        UserId = user.UserId,
        FirstName = user.FirstName,
        LastName = user.LastName,
        TotalExperience = user.Achievements.Sum(a => a.Achievement?.ExperienceReward ?? 0),
        AchievementsCount = user.Achievements.Count,
        TopicsCompleted = user.TopicProgress.Count(p => p.Status == LearningProgressStatus.Mastered)
    };
}
