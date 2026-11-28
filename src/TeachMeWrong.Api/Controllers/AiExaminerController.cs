using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.AiExaminer.ReevaluateAttempt;
using TeachMeWrong.Api.Localization;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class AiExaminerController : ApiControllerBase
{
    public AiExaminerController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpPost("evaluate-attempt/{attemptId:long}")]
    public Task<ActionResult<ApiResponse<ExerciseAssessment>>> ReevaluateAttempt(
        long attemptId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new ReevaluateAttemptCommand(
                attemptId,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken,
            "Attempt successfully evaluated.");
}
