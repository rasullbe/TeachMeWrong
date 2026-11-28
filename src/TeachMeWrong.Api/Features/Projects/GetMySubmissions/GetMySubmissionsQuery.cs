using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.GetMySubmissions;

public sealed record GetMySubmissionsQuery(long UserId, long ProjectId) : IQuery<IReadOnlyList<ProjectSubmission>>;

public sealed class GetMySubmissionsQueryHandler : IRequestHandler<GetMySubmissionsQuery, IReadOnlyList<ProjectSubmission>>
{
    private readonly IProjectService _service;

    public GetMySubmissionsQueryHandler(IProjectService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<ProjectSubmission>> Handle(GetMySubmissionsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetUserSubmissionsAsync(request.UserId, request.ProjectId, cancellationToken);
    }
}
