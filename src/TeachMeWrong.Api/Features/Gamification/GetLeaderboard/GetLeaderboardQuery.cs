using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Mappings;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Gamification.GetLeaderboard;

public sealed record GetLeaderboardQuery(int Top) : IQuery<IReadOnlyList<LeaderboardEntryDto>>;

public sealed class GetLeaderboardQueryHandler : IRequestHandler<GetLeaderboardQuery, IReadOnlyList<LeaderboardEntryDto>>
{
    private readonly IGamificationService _service;

    public GetLeaderboardQueryHandler(IGamificationService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<LeaderboardEntryDto>> Handle(GetLeaderboardQuery request, CancellationToken cancellationToken)
    {
        var users = await _service.GetLeaderboardAsync(request.Top, cancellationToken);
        return users.Select(u => u.ToLeaderboardEntryDto()).ToList();
    }
}
