using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Auth.ChangePassword;

public sealed record ChangePasswordCommand(ChangePasswordDto Dto) : ICommand<string>;

public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, string>
{
    private readonly IAuthService _service;

    public ChangePasswordCommandHandler(IAuthService service)
    {
        _service = service;
    }

    public async Task<string> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        await _service.ChangePasswordAsync(request.Dto, cancellationToken);
        return "Password changed successfully.";
    }
}
