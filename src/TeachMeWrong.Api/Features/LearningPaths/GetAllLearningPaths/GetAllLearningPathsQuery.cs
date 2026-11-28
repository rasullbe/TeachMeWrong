using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.LearningPath;
using LearningPathItem = TeachMeWrong.Api.LearningPath.LearningPath;

namespace TeachMeWrong.Api.Features.LearningPaths.GetAllLearningPaths;

public sealed record GetAllLearningPathsQuery() : IQuery<IReadOnlyList<LearningPathItem>>;

public sealed class GetAllLearningPathsQueryHandler : IRequestHandler<GetAllLearningPathsQuery, IReadOnlyList<LearningPathItem>>
{
    private readonly ILearningPathCatalog _catalog;

    public GetAllLearningPathsQueryHandler(ILearningPathCatalog catalog)
    {
        _catalog = catalog;
    }

    public async Task<IReadOnlyList<LearningPathItem>> Handle(GetAllLearningPathsQuery request, CancellationToken cancellationToken)
    {
        return await Task.FromResult(_catalog.GetAll());
    }
}
