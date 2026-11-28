using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IGamificationRepository
{
    Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default);
    Task<Achievement?> GetAchievementByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default);
    Task<bool> HasAchievementAsync(long userId, long achievementId, CancellationToken cancellationToken = default);
    Task AwardAchievementAsync(UserAchievement userAchievement, CancellationToken cancellationToken = default);
    Task<bool> HasExperienceAwardAsync(long userId, ExperienceAwardSource sourceType, long sourceId, CancellationToken cancellationToken = default);
    Task AwardExperienceAsync(ExperienceAward award, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default);
}
