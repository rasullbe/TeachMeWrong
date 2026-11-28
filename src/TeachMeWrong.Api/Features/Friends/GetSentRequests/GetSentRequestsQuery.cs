using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.GetSentRequests;

public sealed record GetSentRequestsQuery : IQuery<IReadOnlyList<FriendRequestDto>>;

public sealed class GetSentRequestsQueryHandler : IRequestHandler<GetSentRequestsQuery, IReadOnlyList<FriendRequestDto>>
{
    private readonly IFriendService _service;

    public GetSentRequestsQueryHandler(IFriendService service)
    {
        _service = service;
    }

    public Task<IReadOnlyList<FriendRequestDto>> Handle(GetSentRequestsQuery request, CancellationToken cancellationToken) =>
        _service.GetSentRequestsAsync(cancellationToken);
}
