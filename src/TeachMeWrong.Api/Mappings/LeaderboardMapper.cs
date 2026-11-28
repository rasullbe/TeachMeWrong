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
        // ExperiencePoints is the authoritative persisted total (includes achievement rewards).
        TotalExperience = user.ExperiencePoints,
        AchievementsCount = user.Achievements.Count,
        TopicsCompleted = user.TopicProgress.Count(p => p.Status == LearningProgressStatus.Mastered)
    };
}
