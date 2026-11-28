using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.Projects.GetMySubmissions;
using TeachMeWrong.Api.Features.Projects.GetProjectById;
using TeachMeWrong.Api.Features.Projects.GetProjectsByModule;
using TeachMeWrong.Api.Features.Projects.GetSubmission;
using TeachMeWrong.Api.Features.Projects.SubmitProject;
using TeachMeWrong.Api.Features.Projects.SubmitProjectCode;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ApiControllerBase
{
    public ProjectsController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [AllowAnonymous]
    [HttpGet("module/{moduleId:long}")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<LearningProject>>>> GetByModule(
        long moduleId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetProjectsByModuleQuery(moduleId), cancellationToken);

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public Task<ActionResult<ApiResponse<LearningProject>>> GetById(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetProjectByIdQuery(id), cancellationToken);

    [HttpPost("{id:long}/submit")]
    public Task<ActionResult<ApiResponse<ProjectSubmission>>> SubmitProject(
        long id,
        [FromQuery] string repositoryUrl,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new SubmitProjectCommand(id, TryGetUserId() ?? 0, repositoryUrl),
            cancellationToken,
            "Project submitted and evaluated by multi-stage pipeline.");

    [HttpPost("{id:long}/submit-code")]
    public Task<ActionResult<ApiResponse<ProjectSubmission>>> SubmitProjectCode(
        long id,
        [FromBody] ProjectCodeSubmissionDto code,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new SubmitProjectCodeCommand(id, TryGetUserId() ?? 0, code),
            cancellationToken,
            "Project code submitted; automated checks were attempted.");

    [HttpGet("submissions/{submissionId:long}")]
    public Task<ActionResult<ApiResponse<ProjectSubmission>>> GetSubmission(
        long submissionId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetSubmissionQuery(submissionId), cancellationToken);

    [HttpGet("{id:long}/my-submissions")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<ProjectSubmission>>>> GetMySubmissions(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetMySubmissionsQuery(TryGetUserId() ?? 0, id), cancellationToken);
}
