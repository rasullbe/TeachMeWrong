using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.LearningPath;

namespace TeachMeWrong.Api.Features.LearningPaths.GetLearningPathTopic;

public sealed record GetLearningPathTopicQuery(string Id, int Order, string Locale) : IQuery<LearningTopic>;

public sealed class GetLearningPathTopicQueryHandler : IRequestHandler<GetLearningPathTopicQuery, LearningTopic>
{
    private readonly ILearningPathCatalog _catalog;

    public GetLearningPathTopicQueryHandler(ILearningPathCatalog catalog)
    {
        _catalog = catalog;
    }

    public Task<LearningTopic> Handle(GetLearningPathTopicQuery request, CancellationToken cancellationToken)
    {
        var topic = _catalog.FindTopic(request.Id, request.Order, request.Locale);
        if (topic is null)
        {
            throw new NotFoundException($"Topic order '{request.Order}' in learning path '{request.Id}' was not found.");
        }

        return Task.FromResult(topic);
    }
}
