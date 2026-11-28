using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Curriculum.GetTopicDetails;

public sealed record GetTopicDetailsQuery(long Id) : IQuery<Topic>;

public sealed class GetTopicDetailsQueryHandler : IRequestHandler<GetTopicDetailsQuery, Topic>
{
    private readonly ICurriculumService _service;

    public GetTopicDetailsQueryHandler(ICurriculumService service)
    {
        _service = service;
    }

    public async Task<Topic> Handle(GetTopicDetailsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetTopicDetailsAsync(request.Id, cancellationToken);
    }
}
