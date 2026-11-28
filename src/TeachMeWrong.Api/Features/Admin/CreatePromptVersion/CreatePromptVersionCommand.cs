using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Admin.CreatePromptVersion;

public sealed record CreatePromptVersionCommand(PromptAgentType AgentType, string Instructions, string? ChangeSummary, long? CreatedByUserId, bool SetActive) : ICommand<AiPromptVersion>;

public sealed class CreatePromptVersionCommandHandler : IRequestHandler<CreatePromptVersionCommand, AiPromptVersion>
{
    private readonly IAiPromptService _service;

    public CreatePromptVersionCommandHandler(IAiPromptService service)
    {
        _service = service;
    }

    public async Task<AiPromptVersion> Handle(CreatePromptVersionCommand request, CancellationToken cancellationToken)
    {
        return await _service.CreatePromptVersionAsync(request.AgentType, request.Instructions, request.ChangeSummary, request.CreatedByUserId, request.SetActive, cancellationToken);
    }
}
