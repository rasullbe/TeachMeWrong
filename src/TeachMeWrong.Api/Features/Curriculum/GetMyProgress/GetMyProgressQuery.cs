using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Curriculum.GetMyProgress;

public sealed record GetMyProgressQuery(long UserId) : IQuery<IReadOnlyList<TopicProgress>>;

public sealed class GetMyProgressQueryHandler : IRequestHandler<GetMyProgressQuery, IReadOnlyList<TopicProgress>>
{
    private readonly ICurriculumService _service;

    public GetMyProgressQueryHandler(ICurriculumService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<TopicProgress>> Handle(GetMyProgressQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetUserProgressListAsync(request.UserId, cancellationToken);
    }
}
