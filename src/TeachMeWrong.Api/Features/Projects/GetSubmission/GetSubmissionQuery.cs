using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.GetSubmission;

public sealed record GetSubmissionQuery(long SubmissionId) : IQuery<ProjectSubmission>;

public sealed class GetSubmissionQueryHandler : IRequestHandler<GetSubmissionQuery, ProjectSubmission>
{
    private readonly IProjectService _service;

    public GetSubmissionQueryHandler(IProjectService service)
    {
        _service = service;
    }

    public async Task<ProjectSubmission> Handle(GetSubmissionQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetSubmissionAsync(request.SubmissionId, cancellationToken);
    }
}
