using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IGamificationService
{
    Task AwardExperienceAsync(
        long userId,
        int experiencePoints,
        ExperienceAwardSource sourceType,
        long sourceId,
        string reason,
        CancellationToken cancellationToken = default);
    Task CheckAndAwardAchievementsAsync(long userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default);
}
