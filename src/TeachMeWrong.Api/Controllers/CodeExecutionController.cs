using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CodeExecutionController : ControllerBase
{
    private readonly ICodeExecutionService _service;
    private readonly ICurrentUserService _currentUser;

    public CodeExecutionController(ICodeExecutionService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet("languages")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CodeExecutorLanguageDto>>>> Languages(
        CancellationToken cancellationToken)
    {
        var result = await _service.GetLanguagesAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CodeExecutorLanguageDto>>.Ok(result));
    }

    [HttpGet("runs/{runId:long}")]
    public async Task<ActionResult<ApiResponse<CodeExecutionResultDto>>> GetRun(
        long runId,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return Unauthorized(ApiResponse<CodeExecutionResultDto>.Fail("Authenticated user is required."));
        }

        var result = await _service.GetRunAsync(userId.Value, runId, cancellationToken);
        if (result is null)
        {
            return NotFound(ApiResponse<CodeExecutionResultDto>.Fail("Code execution run not found."));
        }

        return Ok(ApiResponse<CodeExecutionResultDto>.Ok(result));
    }

    [HttpPost("execute")]
    [EnableRateLimiting(RateLimitPolicies.Execution)]
    public async Task<ActionResult<ApiResponse<CodeExecutionResultDto>>> Execute(
        [FromBody] ExecuteCodeRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return Unauthorized(ApiResponse<CodeExecutionResultDto>.Fail("Authenticated user is required."));
        }

        var result = await _service.ExecuteAsync(userId.Value, request, cancellationToken);
        return Ok(ApiResponse<CodeExecutionResultDto>.Ok(result));
    }
}
