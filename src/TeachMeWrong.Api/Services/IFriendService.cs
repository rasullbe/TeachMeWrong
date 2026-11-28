using TeachMeWrong.Api.Dtos;

namespace TeachMeWrong.Api.Services;

public interface IFriendService
{
    Task<IReadOnlyList<FriendDto>> GetFriendsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FriendRequestDto>> GetSentRequestsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FriendRequestDto>> GetPendingRequestsAsync(CancellationToken cancellationToken = default);
    Task<FriendRequestDto> SendRequestAsync(SendFriendRequestDto dto, CancellationToken cancellationToken = default);
    Task<FriendDto> RespondAsync(long friendshipId, bool accept, CancellationToken cancellationToken = default);
    Task RemoveAsync(long friendshipId, CancellationToken cancellationToken = default);
}
