using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Friends.GetPendingRequests;

public sealed record GetPendingRequestsQuery : IQuery<IReadOnlyList<FriendRequestDto>>;

public sealed class GetPendingRequestsQueryHandler : IRequestHandler<GetPendingRequestsQuery, IReadOnlyList<FriendRequestDto>>
{
    private readonly IFriendService _service;

    public GetPendingRequestsQueryHandler(IFriendService service)
    {
        _service = service;
    }

    public Task<IReadOnlyList<FriendRequestDto>> Handle(GetPendingRequestsQuery request, CancellationToken cancellationToken) =>
        _service.GetPendingRequestsAsync(cancellationToken);
}
