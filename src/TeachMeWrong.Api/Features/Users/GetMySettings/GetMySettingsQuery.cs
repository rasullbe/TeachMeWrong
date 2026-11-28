using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.GetMySettings;

public sealed record GetMySettingsQuery : IQuery<UserSettingsDto>;

public sealed class GetMySettingsQueryHandler : IRequestHandler<GetMySettingsQuery, UserSettingsDto>
{
    private readonly IUserSettingsService _service;

    public GetMySettingsQueryHandler(IUserSettingsService service)
    {
        _service = service;
    }

    public Task<UserSettingsDto> Handle(GetMySettingsQuery request, CancellationToken cancellationToken) =>
        _service.GetAsync(cancellationToken);
}
