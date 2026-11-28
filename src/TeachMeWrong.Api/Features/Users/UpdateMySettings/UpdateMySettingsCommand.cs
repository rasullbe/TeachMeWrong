using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.UpdateMySettings;

public sealed record UpdateMySettingsCommand(UserSettingsDto Dto) : ICommand<UserSettingsDto>;

public sealed class UpdateMySettingsCommandHandler : IRequestHandler<UpdateMySettingsCommand, UserSettingsDto>
{
    private readonly IUserSettingsService _service;

    public UpdateMySettingsCommandHandler(IUserSettingsService service)
    {
        _service = service;
    }

    public Task<UserSettingsDto> Handle(UpdateMySettingsCommand request, CancellationToken cancellationToken) =>
        _service.UpdateAsync(request.Dto, cancellationToken);
}
