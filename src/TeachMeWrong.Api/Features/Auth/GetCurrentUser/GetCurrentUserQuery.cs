using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery() : IQuery<UserGetDto>;

public sealed class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserGetDto>
{
    private readonly IAuthService _service;

    public GetCurrentUserQueryHandler(IAuthService service)
    {
        _service = service;
    }

    public async Task<UserGetDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetCurrentUserAsync(cancellationToken);
    }
}
