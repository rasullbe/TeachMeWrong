using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.AiTeacher.ExplainConcept;
using TeachMeWrong.Api.Features.AiTeacher.GenerateLesson;
using TeachMeWrong.Api.Localization;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class AiTeacherController : ApiControllerBase
{
    public AiTeacherController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpPost("generate-lesson")]
    public Task<ActionResult<ApiResponse<LessonMaterial>>> GenerateLesson(
        [FromBody] GenerateLessonRequestDto request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new GenerateLessonCommand(
                request.TopicId,
                TryGetUserId() ?? 0,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken,
            "Lesson generated successfully.");

    [HttpPost("explain")]
    public Task<ActionResult<ApiResponse<string>>> ExplainConcept(
        [FromQuery] long topicId,
        [FromBody] string query,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new ExplainConceptCommand(
                topicId,
                query,
                TryGetUserId() ?? 0,
                RequestLocale.FromHeader(Request.Headers.AcceptLanguage.ToString())),
            cancellationToken);
}
