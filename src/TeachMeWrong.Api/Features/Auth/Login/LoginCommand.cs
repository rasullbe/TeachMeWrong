using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Auth.Login;

public sealed record LoginCommand(LoginRequestDto Dto) : ICommand<AuthResponseDto>;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IAuthService _service;

    public LoginCommandHandler(IAuthService service)
    {
        _service = service;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await _service.LoginAsync(request.Dto, cancellationToken);
    }
}
