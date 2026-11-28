using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.GetUserById;

public sealed record GetUserByIdQuery(long Id) : IQuery<UserGetDto>;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserGetDto>
{
    private readonly IUserService _service;

    public GetUserByIdQueryHandler(IUserService service)
    {
        _service = service;
    }

    public async Task<UserGetDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetByIdAsync(request.Id, cancellationToken);
    }
}
