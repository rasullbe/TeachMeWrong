using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.SubmitProjectCode;

public sealed record SubmitProjectCodeCommand(long Id, long UserId, ProjectCodeSubmissionDto Code) : ICommand<ProjectSubmission>;

public sealed class SubmitProjectCodeCommandHandler : IRequestHandler<SubmitProjectCodeCommand, ProjectSubmission>
{
    private readonly IProjectService _service;

    public SubmitProjectCodeCommandHandler(IProjectService service)
    {
        _service = service;
    }

    public Task<ProjectSubmission> Handle(SubmitProjectCodeCommand request, CancellationToken cancellationToken) =>
        _service.SubmitProjectWithCodeAsync(request.Id, request.UserId, request.Code, cancellationToken);
}
