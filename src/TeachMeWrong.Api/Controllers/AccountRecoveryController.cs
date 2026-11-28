using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Features.AccountRecovery.ForgotPassword;
using TeachMeWrong.Api.Features.AccountRecovery.ResetPassword;
using TeachMeWrong.Api.Features.AccountRecovery.SendVerificationEmail;
using TeachMeWrong.Api.Features.AccountRecovery.VerifyEmail;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
public class AccountRecoveryController : ApiControllerBase
{
    public AccountRecoveryController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [EnableRateLimiting(RateLimitPolicies.Recovery)]
    [HttpPost("password/forgot")]
    public Task<ActionResult<ApiResponse<string>>> ForgotPassword(
        [FromBody] ForgotPasswordDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new ForgotPasswordCommand(dto), cancellationToken);

    [EnableRateLimiting(RateLimitPolicies.Recovery)]
    [HttpPost("password/reset")]
    public Task<ActionResult<ApiResponse<string>>> ResetPassword(
        [FromBody] ResetPasswordDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new ResetPasswordCommand(dto), cancellationToken);

    [Authorize]
    [EnableRateLimiting(RateLimitPolicies.Recovery)]
    [HttpPost("email/send-verification")]
    public Task<ActionResult<ApiResponse<string>>> SendVerification(CancellationToken cancellationToken) =>
        ExecuteAsync(new SendVerificationEmailCommand(), cancellationToken);

    [EnableRateLimiting(RateLimitPolicies.Recovery)]
    [HttpPost("email/verify")]
    public Task<ActionResult<ApiResponse<string>>> VerifyEmail(
        [FromBody] VerifyEmailDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new VerifyEmailCommand(dto), cancellationToken);
}
