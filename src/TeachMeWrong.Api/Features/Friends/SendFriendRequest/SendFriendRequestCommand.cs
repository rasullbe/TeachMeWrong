using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.SendFriendRequest;

public sealed record SendFriendRequestCommand(SendFriendRequestDto Dto) : ICommand<FriendRequestDto>;

public sealed class SendFriendRequestCommandHandler : IRequestHandler<SendFriendRequestCommand, FriendRequestDto>
{
    private readonly IFriendService _service;

    public SendFriendRequestCommandHandler(IFriendService service)
    {
        _service = service;
    }

    public Task<FriendRequestDto> Handle(SendFriendRequestCommand request, CancellationToken cancellationToken) =>
        _service.SendRequestAsync(request.Dto, cancellationToken);
}
