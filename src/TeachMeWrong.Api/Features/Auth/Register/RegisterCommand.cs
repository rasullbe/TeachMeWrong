using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Auth.Register;

public sealed record RegisterCommand(UserCreateDto Dto) : ICommand<AuthResponseDto>;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IAuthService _service;

    public RegisterCommandHandler(IAuthService service)
    {
        _service = service;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await _service.RegisterAsync(request.Dto, cancellationToken);
    }
}
