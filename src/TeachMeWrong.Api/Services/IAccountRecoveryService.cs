using TeachMeWrong.Api.Dtos;

namespace TeachMeWrong.Api.Services;

public interface IAccountRecoveryService
{
    Task RequestPasswordResetAsync(ForgotPasswordDto dto, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default);
    Task RequestEmailVerificationAsync(CancellationToken cancellationToken = default);
    Task VerifyEmailAsync(VerifyEmailDto dto, CancellationToken cancellationToken = default);
}
