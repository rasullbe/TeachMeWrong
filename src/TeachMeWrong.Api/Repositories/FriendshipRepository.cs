using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class FriendshipRepository : IFriendshipRepository
{
    private readonly AppDbContext _db;

    public FriendshipRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Friendship?> GetByIdAsync(long friendshipId, CancellationToken cancellationToken = default) =>
        _db.Friendships
            .Include(f => f.Requester)
            .Include(f => f.Addressee)
            .FirstOrDefaultAsync(f => f.FriendshipId == friendshipId, cancellationToken);

    public Task<Friendship?> GetPairAsync(long userA, long userB, CancellationToken cancellationToken = default)
    {
        var low = Math.Min(userA, userB);
        var high = Math.Max(userA, userB);
        return _db.Friendships
            .FirstOrDefaultAsync(f => f.LowUserId == low && f.HighUserId == high, cancellationToken);
    }

    public async Task<IReadOnlyList<Friendship>> GetFriendsAsync(long userId, CancellationToken cancellationToken = default) =>
        await QueryWithUsers()
            .Where(f => f.Status == FriendshipStatus.Accepted && (f.RequesterId == userId || f.AddresseeId == userId))
            .OrderBy(f => f.RespondedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Friendship>> GetPendingReceivedAsync(long userId, CancellationToken cancellationToken = default) =>
        await QueryWithUsers()
            .Where(f => f.Status == FriendshipStatus.Pending && f.AddresseeId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Friendship>> GetSentAsync(long userId, CancellationToken cancellationToken = default) =>
        await QueryWithUsers()
            .Where(f => f.Status == FriendshipStatus.Pending && f.RequesterId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Friendship friendship, CancellationToken cancellationToken = default) =>
        await _db.Friendships.AddAsync(friendship, cancellationToken);

    public Task UpdateAsync(Friendship friendship, CancellationToken cancellationToken = default)
    {
        _db.Friendships.Update(friendship);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Friendship friendship, CancellationToken cancellationToken = default)
    {
        _db.Friendships.Remove(friendship);
        return Task.CompletedTask;
    }

    private IQueryable<Friendship> QueryWithUsers() =>
        _db.Friendships
            .Include(f => f.Requester)
            .Include(f => f.Addressee);
}
