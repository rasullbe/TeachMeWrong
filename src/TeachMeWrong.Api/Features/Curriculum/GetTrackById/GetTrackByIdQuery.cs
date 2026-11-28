using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Curriculum.GetTrackById;

public sealed record GetTrackByIdQuery(long Id) : IQuery<LanguageTrack>;

public sealed class GetTrackByIdQueryHandler : IRequestHandler<GetTrackByIdQuery, LanguageTrack>
{
    private readonly ICurriculumService _service;

    public GetTrackByIdQueryHandler(ICurriculumService service)
    {
        _service = service;
    }

    public async Task<LanguageTrack> Handle(GetTrackByIdQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetTrackByIdAsync(request.Id, cancellationToken);
    }
}
