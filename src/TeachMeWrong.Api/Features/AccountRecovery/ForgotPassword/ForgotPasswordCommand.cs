using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AccountRecovery.ForgotPassword;

public sealed record ForgotPasswordCommand(ForgotPasswordDto Dto) : ICommand<string>;

public sealed class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, string>
{
    private readonly IAccountRecoveryService _service;

    public ForgotPasswordCommandHandler(IAccountRecoveryService service)
    {
        _service = service;
    }

    public async Task<string> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        await _service.RequestPasswordResetAsync(request.Dto, cancellationToken);
        return "If an account exists for that address, reset instructions have been sent.";
    }
}
