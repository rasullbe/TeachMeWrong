using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.Curriculum.GetMyProgress;
using TeachMeWrong.Api.Features.Curriculum.GetTopicDetails;
using TeachMeWrong.Api.Features.Curriculum.GetTrackById;
using TeachMeWrong.Api.Features.Curriculum.GetTracks;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
public class CurriculumController : ApiControllerBase
{
    public CurriculumController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet("tracks")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<LanguageTrack>>>> GetTracks(
        [FromQuery] bool includeUnpublished = false,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new GetTracksQuery(includeUnpublished), cancellationToken);

    [HttpGet("tracks/{id:long}")]
    public Task<ActionResult<ApiResponse<LanguageTrack>>> GetTrackById(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetTrackByIdQuery(id), cancellationToken);

    [HttpGet("topics/{id:long}")]
    public Task<ActionResult<ApiResponse<Topic>>> GetTopicDetails(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetTopicDetailsQuery(id), cancellationToken);

    [Authorize]
    [HttpGet("my-progress")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<TopicProgress>>>> GetMyProgress(
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetMyProgressQuery(TryGetUserId() ?? 0), cancellationToken);
}
