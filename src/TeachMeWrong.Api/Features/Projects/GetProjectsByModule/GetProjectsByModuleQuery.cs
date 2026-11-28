using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Projects.GetProjectsByModule;

public sealed record GetProjectsByModuleQuery(long ModuleId) : IQuery<IReadOnlyList<LearningProject>>;

public sealed class GetProjectsByModuleQueryHandler : IRequestHandler<GetProjectsByModuleQuery, IReadOnlyList<LearningProject>>
{
    private readonly IProjectService _service;

    public GetProjectsByModuleQueryHandler(IProjectService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<LearningProject>> Handle(GetProjectsByModuleQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetProjectsByModuleAsync(request.ModuleId, cancellationToken);
    }
}
