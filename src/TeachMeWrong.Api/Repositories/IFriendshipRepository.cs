using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IFriendshipRepository
{
    Task<Friendship?> GetByIdAsync(long friendshipId, CancellationToken cancellationToken = default);
    Task<Friendship?> GetPairAsync(long userA, long userB, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Friendship>> GetFriendsAsync(long userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Friendship>> GetPendingReceivedAsync(long userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Friendship>> GetSentAsync(long userId, CancellationToken cancellationToken = default);
    Task AddAsync(Friendship friendship, CancellationToken cancellationToken = default);
    Task UpdateAsync(Friendship friendship, CancellationToken cancellationToken = default);
    Task DeleteAsync(Friendship friendship, CancellationToken cancellationToken = default);
}
