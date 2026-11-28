using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Admin.GetPromptHistory;

public sealed record GetPromptHistoryQuery(PromptAgentType AgentType) : IQuery<IReadOnlyList<AiPromptVersion>>;

public sealed class GetPromptHistoryQueryHandler : IRequestHandler<GetPromptHistoryQuery, IReadOnlyList<AiPromptVersion>>
{
    private readonly IAiPromptService _service;

    public GetPromptHistoryQueryHandler(IAiPromptService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<AiPromptVersion>> Handle(GetPromptHistoryQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetPromptHistoryAsync(request.AgentType, cancellationToken);
    }
}
