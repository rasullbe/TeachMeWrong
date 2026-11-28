using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.Admin.CreatePromptVersion;
using TeachMeWrong.Api.Features.Admin.GetAnalytics;
using TeachMeWrong.Api.Features.Admin.GetAuditLogs;
using TeachMeWrong.Api.Features.Admin.GetPromptHistory;
using TeachMeWrong.Api.Features.Admin.PublishTrack;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Policy = AuthPolicies.RequireAdmin)]
public class AdminController : ApiControllerBase
{
    public AdminController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet("analytics")]
    public Task<ActionResult<ApiResponse<AnalyticsSummaryDto>>> GetAnalytics(CancellationToken cancellationToken) =>
        ExecuteAsync(new GetAnalyticsQuery(), cancellationToken);

    [HttpGet("audit-logs")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<AdminAuditLog>>>> GetAuditLogs(
        [FromQuery] int count = 50,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new GetAuditLogsQuery(count), cancellationToken);

    [HttpPost("tracks/{id:long}/publish")]
    public Task<ActionResult<ApiResponse<string>>> PublishTrack(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new PublishTrackCommand(id, TryGetUserId()), cancellationToken);

    [HttpGet("prompts/{agentType}")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<AiPromptVersion>>>> GetPromptHistory(
        PromptAgentType agentType,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetPromptHistoryQuery(agentType), cancellationToken);

    [HttpPost("prompts")]
    public Task<ActionResult<ApiResponse<AiPromptVersion>>> CreatePromptVersion(
        [FromBody] CreatePromptVersionDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            new CreatePromptVersionCommand(
                dto.AgentType,
                dto.Instructions,
                dto.ChangeSummary,
                TryGetUserId(),
                dto.SetActive),
            cancellationToken,
            "Prompt version registered successfully.");
}
