using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.RespondFriendRequest;

public sealed record RespondFriendRequestCommand(long FriendshipId, bool Accept) : ICommand<FriendDto>;

public sealed class RespondFriendRequestCommandHandler : IRequestHandler<RespondFriendRequestCommand, FriendDto>
{
    private readonly IFriendService _service;

    public RespondFriendRequestCommandHandler(IFriendService service)
    {
        _service = service;
    }

    public Task<FriendDto> Handle(RespondFriendRequestCommand request, CancellationToken cancellationToken) =>
        _service.RespondAsync(request.FriendshipId, request.Accept, cancellationToken);
}
