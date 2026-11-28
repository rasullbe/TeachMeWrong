using MediatR;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Features.LearningPaths.GetAllLearningPaths;
using TeachMeWrong.Api.Features.LearningPaths.GetLearningPathById;
using TeachMeWrong.Api.Features.LearningPaths.GetLearningPathTopic;
using TeachMeWrong.Api.Services;
using LearningPathItem = TeachMeWrong.Api.LearningPath.LearningPath;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
public class LearningPathsController : ApiControllerBase
{
    public LearningPathsController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet]
    public Task<ActionResult<ApiResponse<IReadOnlyList<LearningPathItem>>>> GetAll(
        [FromQuery] string? locale,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetAllLearningPathsQuery(ResolveLocale(locale)), cancellationToken);

    [HttpGet("{id}")]
    public Task<ActionResult<ApiResponse<LearningPathItem>>> GetById(
        string id,
        [FromQuery] string? locale,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetLearningPathByIdQuery(id, ResolveLocale(locale)), cancellationToken);

    [HttpGet("{id}/topics/{order:int}")]
    public Task<ActionResult<ApiResponse<LearningPath.LearningTopic>>> GetTopic(
        string id,
        int order,
        [FromQuery] string? locale,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetLearningPathTopicQuery(id, order, ResolveLocale(locale)), cancellationToken);
}
