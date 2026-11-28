using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AccountRecovery.SendVerificationEmail;

public sealed record SendVerificationEmailCommand : ICommand<string>;

public sealed class SendVerificationEmailCommandHandler : IRequestHandler<SendVerificationEmailCommand, string>
{
    private readonly IAccountRecoveryService _service;

    public SendVerificationEmailCommandHandler(IAccountRecoveryService service)
    {
        _service = service;
    }

    public async Task<string> Handle(SendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        await _service.RequestEmailVerificationAsync(cancellationToken);
        return "If verification is needed, a link has been sent to your email address.";
    }
}
