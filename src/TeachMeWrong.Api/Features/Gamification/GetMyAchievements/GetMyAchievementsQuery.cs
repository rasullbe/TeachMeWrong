using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Gamification.GetMyAchievements;

public sealed record GetMyAchievementsQuery(long UserId) : IQuery<IReadOnlyList<UserAchievement>>;

public sealed class GetMyAchievementsQueryHandler : IRequestHandler<GetMyAchievementsQuery, IReadOnlyList<UserAchievement>>
{
    private readonly IGamificationService _service;

    public GetMyAchievementsQueryHandler(IGamificationService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<UserAchievement>> Handle(GetMyAchievementsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetUserAchievementsAsync(request.UserId, cancellationToken);
    }
}
