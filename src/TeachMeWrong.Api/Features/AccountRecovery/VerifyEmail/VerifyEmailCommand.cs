using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AccountRecovery.VerifyEmail;

public sealed record VerifyEmailCommand(VerifyEmailDto Dto) : ICommand<string>;

public sealed class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, string>
{
    private readonly IAccountRecoveryService _service;

    public VerifyEmailCommandHandler(IAccountRecoveryService service)
    {
        _service = service;
    }

    public async Task<string> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        await _service.VerifyEmailAsync(request.Dto, cancellationToken);
        return "Email verified successfully.";
    }
}
