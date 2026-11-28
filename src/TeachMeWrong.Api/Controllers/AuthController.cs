using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Features.Auth.ChangePassword;
using TeachMeWrong.Api.Features.Auth.GetCurrentUser;
using TeachMeWrong.Api.Features.Auth.Login;
using TeachMeWrong.Api.Features.Auth.Register;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    public AuthController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [HttpPost("register")]
    public Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromBody] UserCreateDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new RegisterCommand(dto), cancellationToken, "User registered successfully.");

    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [HttpPost("login")]
    public Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginRequestDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new LoginCommand(dto), cancellationToken, "Login successful.");

    [Authorize]
    [HttpGet("me")]
    public Task<ActionResult<ApiResponse<UserGetDto>>> GetCurrentUser(CancellationToken cancellationToken) =>
        ExecuteAsync(new GetCurrentUserQuery(), cancellationToken);

    [Authorize]
    [HttpPost("change-password")]
    public Task<ActionResult<ApiResponse<string>>> ChangePassword(
        [FromBody] ChangePasswordDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new ChangePasswordCommand(dto), cancellationToken, "Password changed successfully.");
}
