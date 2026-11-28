using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.LearningPath;
using LearningPathItem = TeachMeWrong.Api.LearningPath.LearningPath;

namespace TeachMeWrong.Api.Features.LearningPaths.GetLearningPathById;

public sealed record GetLearningPathByIdQuery(string Id) : IQuery<LearningPathItem>;

public sealed class GetLearningPathByIdQueryHandler : IRequestHandler<GetLearningPathByIdQuery, LearningPathItem>
{
    private readonly ILearningPathCatalog _catalog;

    public GetLearningPathByIdQueryHandler(ILearningPathCatalog catalog)
    {
        _catalog = catalog;
    }

    public async Task<LearningPathItem> Handle(GetLearningPathByIdQuery request, CancellationToken cancellationToken)
    {
        var path = _catalog.FindById(request.Id);
        if (path == null)
        {
            throw new NotFoundException($"Learning path '{request.Id}' was not found.");
        }
        return await Task.FromResult(path);
    }
}
