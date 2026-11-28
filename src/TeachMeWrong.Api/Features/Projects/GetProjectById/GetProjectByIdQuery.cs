using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.GetProjectById;

public sealed record GetProjectByIdQuery(long Id) : IQuery<LearningProject>;

public sealed class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, LearningProject>
{
    private readonly IProjectService _service;

    public GetProjectByIdQueryHandler(IProjectService service)
    {
        _service = service;
    }

    public async Task<LearningProject> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetProjectDetailsAsync(request.Id, cancellationToken);
    }
}
