using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.RemoveFriend;

public sealed record RemoveFriendCommand(long FriendshipId) : ICommand<string>;

public sealed class RemoveFriendCommandHandler : IRequestHandler<RemoveFriendCommand, string>
{
    private readonly IFriendService _service;

    public RemoveFriendCommandHandler(IFriendService service)
    {
        _service = service;
    }

    public async Task<string> Handle(RemoveFriendCommand request, CancellationToken cancellationToken)
    {
        await _service.RemoveAsync(request.FriendshipId, cancellationToken);
        return "Friendship removed.";
    }
}
