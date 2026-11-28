using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AccountRecovery.ResetPassword;

public sealed record ResetPasswordCommand(ResetPasswordDto Dto) : ICommand<string>;

public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, string>
{
    private readonly IAccountRecoveryService _service;

    public ResetPasswordCommandHandler(IAccountRecoveryService service)
    {
        _service = service;
    }

    public async Task<string> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        await _service.ResetPasswordAsync(request.Dto, cancellationToken);
        return "Password reset successfully.";
    }
}
