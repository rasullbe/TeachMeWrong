using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.Exercises.GetExerciseById;
using TeachMeWrong.Api.Features.Exercises.GetExercisesByTopic;
using TeachMeWrong.Api.Features.Exercises.GetMyAttempts;
using TeachMeWrong.Api.Features.Exercises.SubmitAttempt;
using TeachMeWrong.Api.Localization;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class ExercisesController : ApiControllerBase
{
    public ExercisesController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet("topic/{topicId:long}")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<Exercise>>>> GetByTopic(
        long topicId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetExercisesByTopicQuery(
                topicId,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken);

    [HttpGet("{id:long}")]
    public Task<ActionResult<ApiResponse<Exercise>>> GetById(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GetExerciseByIdQuery(
                id,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken);

    [HttpPost("{id:long}/attempt")]
    public Task<ActionResult<ApiResponse<ExerciseAttempt>>> SubmitAttempt(
        long id,
        [FromBody] EvaluateAttemptRequestDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new SubmitAttemptCommand(
                id,
                TryGetUserId() ?? 0,
                dto.StudentResponse,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken,
            "Attempt submitted and evaluated by AI Examiner.");

    [HttpGet("{id:long}/my-attempts")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<ExerciseAttempt>>>> GetMyAttempts(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetMyAttemptsQuery(TryGetUserId() ?? 0, id), cancellationToken);
}
