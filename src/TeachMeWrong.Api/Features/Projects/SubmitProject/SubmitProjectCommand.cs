using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.SubmitProject;

public sealed record SubmitProjectCommand(long Id, long UserId, string RepositoryUrl) : ICommand<ProjectSubmission>;

public sealed class SubmitProjectCommandHandler : IRequestHandler<SubmitProjectCommand, ProjectSubmission>
{
    private readonly IProjectService _service;

    public SubmitProjectCommandHandler(IProjectService service)
    {
        _service = service;
    }

    public async Task<ProjectSubmission> Handle(SubmitProjectCommand request, CancellationToken cancellationToken)
    {
        return await _service.SubmitProjectAsync(request.Id, request.UserId, request.RepositoryUrl, cancellationToken);
    }
}
