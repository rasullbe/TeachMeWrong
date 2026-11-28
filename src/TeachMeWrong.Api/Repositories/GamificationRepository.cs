using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class GamificationRepository : IGamificationRepository
{
    private readonly AppDbContext _context;

    public GamificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default) =>
        await _context.Achievements
            .Where(a => a.IsActive)
            .OrderBy(a => a.ExperienceReward)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<Achievement?> GetAchievementByIdAsync(long id, CancellationToken cancellationToken = default) =>
        await _context.Achievements.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        await _context.UserAchievements
            .Include(ua => ua.Achievement)
            .Where(ua => ua.UserId == userId)
            .OrderByDescending(ua => ua.EarnedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<bool> HasAchievementAsync(long userId, long achievementId, CancellationToken cancellationToken = default) =>
        await _context.UserAchievements
            .AnyAsync(ua => ua.UserId == userId && ua.AchievementId == achievementId, cancellationToken);

    public async Task AwardAchievementAsync(UserAchievement userAchievement, CancellationToken cancellationToken = default)
    {
        userAchievement.EarnedAt = DateTimeOffset.UtcNow;
        await _context.UserAchievements.AddAsync(userAchievement, cancellationToken);
    }

    public async Task<bool> HasExperienceAwardAsync(
        long userId,
        ExperienceAwardSource sourceType,
        long sourceId,
        CancellationToken cancellationToken = default) =>
        await _context.ExperienceAwards
            .AnyAsync(
                award => award.UserId == userId &&
                         award.SourceType == sourceType &&
                         award.SourceId == sourceId,
                cancellationToken);

    public async Task AwardExperienceAsync(ExperienceAward award, CancellationToken cancellationToken = default)
    {
        award.AwardedAt = DateTimeOffset.UtcNow;
        await _context.ExperienceAwards.AddAsync(award, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default) =>
        await _context.Users
            .Where(u => u.IsActive)
            .Include(u => u.Achievements)
                .ThenInclude(a => a.Achievement)
            .Include(u => u.TopicProgress)
            .AsSplitQuery()
            .OrderByDescending(u => u.ExperiencePoints)
            .ThenByDescending(u => u.Achievements.Sum(a => a.Achievement != null ? a.Achievement.ExperienceReward : 0))
            .Take(top)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
}
