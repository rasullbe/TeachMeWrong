using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.GetAllUsers;

public sealed record GetAllUsersQuery() : IQuery<IReadOnlyList<UserGetDto>>;

public sealed class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserGetDto>>
{
    private readonly IUserService _service;

    public GetAllUsersQueryHandler(IUserService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<UserGetDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetAllAsync(cancellationToken);
    }
}
