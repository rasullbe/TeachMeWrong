using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Curriculum.GetTracks;

public sealed record GetTracksQuery(bool IncludeUnpublished) : IQuery<IReadOnlyList<LanguageTrack>>;

public sealed class GetTracksQueryHandler : IRequestHandler<GetTracksQuery, IReadOnlyList<LanguageTrack>>
{
    private readonly ICurriculumService _service;

    public GetTracksQueryHandler(ICurriculumService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<LanguageTrack>> Handle(GetTracksQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetTracksAsync(request.IncludeUnpublished, cancellationToken);
    }
}
