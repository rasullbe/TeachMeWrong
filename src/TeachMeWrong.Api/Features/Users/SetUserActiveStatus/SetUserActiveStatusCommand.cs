using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Users.SetUserActiveStatus;

public sealed record SetUserActiveStatusCommand(long Id, bool IsActive) : ICommand<string>;

public sealed class SetUserActiveStatusCommandHandler : IRequestHandler<SetUserActiveStatusCommand, string>
{
    private readonly IUserService _service;

    public SetUserActiveStatusCommandHandler(IUserService service)
    {
        _service = service;
    }

    public async Task<string> Handle(SetUserActiveStatusCommand request, CancellationToken cancellationToken)
    {
        await _service.SetActiveStatusAsync(request.Id, request.IsActive, cancellationToken);
        return $"User status updated to {(request.IsActive ? "active" : "inactive")}.";
    }
}
