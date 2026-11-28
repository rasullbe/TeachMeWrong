using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Admin.PublishTrack;

public sealed record PublishTrackCommand(long Id, long? UserId) : ICommand<string>;

public sealed class PublishTrackCommandHandler : IRequestHandler<PublishTrackCommand, string>
{
    private readonly IAdminService _service;

    public PublishTrackCommandHandler(IAdminService service)
    {
        _service = service;
    }

    public async Task<string> Handle(PublishTrackCommand request, CancellationToken cancellationToken)
    {
        await _service.PublishTrackAsync(request.Id, request.UserId, cancellationToken);
        return $"Track {request.Id} published successfully.";
    }
}
