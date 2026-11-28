using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Gamification.GetAllAchievements;

public sealed record GetAllAchievementsQuery() : IQuery<IReadOnlyList<Achievement>>;

public sealed class GetAllAchievementsQueryHandler : IRequestHandler<GetAllAchievementsQuery, IReadOnlyList<Achievement>>
{
    private readonly IGamificationService _service;

    public GetAllAchievementsQueryHandler(IGamificationService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<Achievement>> Handle(GetAllAchievementsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetAllAchievementsAsync(cancellationToken);
    }
}
