using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class UserSettingsRepository : IUserSettingsRepository
{
    private readonly AppDbContext _db;

    public UserSettingsRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<string>> GetDirectionsAsync(long userId, CancellationToken cancellationToken = default) =>
        await _db.UserLearningDirections
            .Where(d => d.UserId == userId)
            .Select(d => d.Direction)
            .OrderBy(d => d)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task ReplaceDirectionsAsync(long userId, IEnumerable<string> directions, CancellationToken cancellationToken = default)
    {
        var existing = await _db.UserLearningDirections
            .Where(d => d.UserId == userId)
            .ToListAsync(cancellationToken);

        _db.UserLearningDirections.RemoveRange(existing);

        foreach (var direction in directions)
        {
            await _db.UserLearningDirections.AddAsync(new UserLearningDirection
            {
                UserId = userId,
                Direction = direction
            }, cancellationToken);
        }
    }
}
