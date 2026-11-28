using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.LearningPath;
using LearningPathItem = TeachMeWrong.Api.LearningPath.LearningPath;

namespace TeachMeWrong.Api.Features.LearningPaths.GetAllLearningPaths;

public sealed record GetAllLearningPathsQuery(string Locale) : IQuery<IReadOnlyList<LearningPathItem>>;

public sealed class GetAllLearningPathsQueryHandler : IRequestHandler<GetAllLearningPathsQuery, IReadOnlyList<LearningPathItem>>
{
    private readonly ILearningPathCatalog _catalog;

    public GetAllLearningPathsQueryHandler(ILearningPathCatalog catalog)
    {
        _catalog = catalog;
    }

    public Task<IReadOnlyList<LearningPathItem>> Handle(GetAllLearningPathsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_catalog.GetAll(request.Locale));
}
