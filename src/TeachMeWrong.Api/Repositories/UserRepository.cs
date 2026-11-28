using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public override async Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(u => u.LearningDirections)
            .FirstOrDefaultAsync(u => u.UserId == id, cancellationToken);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await DbSet.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        await DbSet.AnyAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

    public async Task<User?> GetUserWithProgressAsync(long userId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(u => u.TopicProgress)
                .ThenInclude(p => p.Topic)
            .Include(u => u.ExerciseAttempts)
            .Include(u => u.ProjectSubmissions)
                .ThenInclude(s => s.FinalEvaluations)
            .Include(u => u.LearningDirections)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

    public async Task<User?> GetUserWithAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(u => u.Achievements)
                .ThenInclude(a => a.Achievement)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
}
