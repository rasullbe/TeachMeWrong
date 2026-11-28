using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class FriendService : IFriendService
{
    private readonly IFriendshipRepository _friendships;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public FriendService(
        IFriendshipRepository friendships,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _friendships = friendships;
        _users = users;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<FriendDto>> GetFriendsAsync(CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var rows = await _friendships.GetFriendsAsync(actorId, cancellationToken);
        return rows.Select(row => ToFriendDto(row, actorId)).ToList();
    }

    public async Task<IReadOnlyList<FriendRequestDto>> GetSentRequestsAsync(CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var rows = await _friendships.GetSentAsync(actorId, cancellationToken);
        return rows.Select(row => ToRequestDto(row, actorId, "Sent")).ToList();
    }

    public async Task<IReadOnlyList<FriendRequestDto>> GetPendingRequestsAsync(CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var rows = await _friendships.GetPendingReceivedAsync(actorId, cancellationToken);
        return rows.Select(row => ToRequestDto(row, actorId, "Received")).ToList();
    }

    public async Task<FriendRequestDto> SendRequestAsync(SendFriendRequestDto dto, CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var email = dto.Email.Trim().ToLowerInvariant();
        var target = await _users.GetByEmailAsync(email, cancellationToken)
                     ?? throw new NotFoundException("User", email);

        if (target.UserId == actorId)
        {
            throw new ValidationException("You cannot send a friend request to yourself.");
        }

        if (!target.AllowFriendRequests)
        {
            throw new ForbiddenException("This user does not accept friend requests.");
        }

        var existing = await _friendships.GetPairAsync(actorId, target.UserId, cancellationToken);
        if (existing != null)
        {
            switch (existing.Status)
            {
                case FriendshipStatus.Accepted:
                    throw new ConflictException("You are already friends.");
                case FriendshipStatus.Pending when existing.RequesterId == actorId:
                    throw new ConflictException("A friend request is already pending.");
                case FriendshipStatus.Pending:
                    throw new ConflictException("This user already sent you a friend request.");
            }
        }

        var now = DateTimeOffset.UtcNow;
        var friendship = existing ?? new Friendship
        {
            LowUserId = Math.Min(actorId, target.UserId),
            HighUserId = Math.Max(actorId, target.UserId)
        };

        friendship.RequesterId = actorId;
        friendship.AddresseeId = target.UserId;
        friendship.Status = FriendshipStatus.Pending;
        friendship.CreatedAt = now;
        friendship.RespondedAt = null;

        if (existing == null)
        {
            await _friendships.AddAsync(friendship, cancellationToken);
        }
        else
        {
            await _friendships.UpdateAsync(friendship, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new FriendRequestDto
        {
            FriendshipId = friendship.FriendshipId,
            UserId = target.UserId,
            FirstName = target.FirstName,
            LastName = target.LastName,
            Direction = "Sent",
            CreatedAt = friendship.CreatedAt
        };
    }

    public async Task<FriendDto> RespondAsync(long friendshipId, bool accept, CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var friendship = await _friendships.GetByIdAsync(friendshipId, cancellationToken)
                         ?? throw new NotFoundException("Friendship", friendshipId);

        if (friendship.AddresseeId != actorId)
        {
            throw new ForbiddenException("Only the request recipient can respond.");
        }

        if (friendship.Status != FriendshipStatus.Pending)
        {
            throw new ConflictException("This friend request is no longer pending.");
        }

        friendship.Status = accept ? FriendshipStatus.Accepted : FriendshipStatus.Declined;
        friendship.RespondedAt = DateTimeOffset.UtcNow;
        await _friendships.UpdateAsync(friendship, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new FriendDto
        {
            FriendshipId = friendship.FriendshipId,
            UserId = friendship.RequesterId,
            FirstName = friendship.Requester.FirstName,
            LastName = friendship.Requester.LastName,
            Email = friendship.Requester.ShowEmailToFriends ? friendship.Requester.Email : null,
            Since = accept ? friendship.RespondedAt : null
        };
    }

    public async Task RemoveAsync(long friendshipId, CancellationToken cancellationToken = default)
    {
        var actorId = GetActorId();
        var friendship = await _friendships.GetByIdAsync(friendshipId, cancellationToken)
                         ?? throw new NotFoundException("Friendship", friendshipId);

        if (friendship.RequesterId != actorId && friendship.AddresseeId != actorId)
        {
            throw new ForbiddenException("You are not part of this friendship.");
        }

        await _friendships.DeleteAsync(friendship, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private long GetActorId() => _currentUser.UserId ?? throw new UnauthorizedException();

    private static FriendDto ToFriendDto(Friendship row, long actorId)
    {
        var other = row.RequesterId == actorId ? row.Addressee : row.Requester;
        return new FriendDto
        {
            FriendshipId = row.FriendshipId,
            UserId = other.UserId,
            FirstName = other.FirstName,
            LastName = other.LastName,
            Email = other.ShowEmailToFriends ? other.Email : null,
            Since = row.RespondedAt
        };
    }

    private static FriendRequestDto ToRequestDto(Friendship row, long actorId, string direction)
    {
        var other = row.RequesterId == actorId ? row.Addressee : row.Requester;
        return new FriendRequestDto
        {
            FriendshipId = row.FriendshipId,
            UserId = other.UserId,
            FirstName = other.FirstName,
            LastName = other.LastName,
            Direction = direction,
            CreatedAt = row.CreatedAt
        };
    }
}
