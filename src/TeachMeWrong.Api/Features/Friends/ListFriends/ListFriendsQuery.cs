using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.ListFriends;

public sealed record ListFriendsQuery : IQuery<IReadOnlyList<FriendDto>>;

public sealed class ListFriendsQueryHandler : IRequestHandler<ListFriendsQuery, IReadOnlyList<FriendDto>>
{
    private readonly IFriendService _service;

    public ListFriendsQueryHandler(IFriendService service)
    {
        _service = service;
    }

    public Task<IReadOnlyList<FriendDto>> Handle(ListFriendsQuery request, CancellationToken cancellationToken) =>
        _service.GetFriendsAsync(cancellationToken);
}
