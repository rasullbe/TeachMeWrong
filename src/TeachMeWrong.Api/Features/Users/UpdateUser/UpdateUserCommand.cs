using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.UpdateUser;

public sealed record UpdateUserCommand(long Id, UserUpdateDto Dto) : ICommand<UserGetDto>;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserGetDto>
{
    private readonly IUserService _service;

    public UpdateUserCommandHandler(IUserService service)
    {
        _service = service;
    }

    public async Task<UserGetDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        return await _service.UpdateAsync(request.Id, request.Dto, cancellationToken);
    }
}
