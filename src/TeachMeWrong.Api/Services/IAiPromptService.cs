using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IAiPromptService
{
    Task<AiPromptVersion?> GetActivePromptAsync(PromptAgentType agentType, CancellationToken cancellationToken = default);
    Task<AiPromptVersion> CreatePromptVersionAsync(PromptAgentType agentType, string instructions, string? changeSummary, long? userId, bool setActive = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AiPromptVersion>> GetPromptHistoryAsync(PromptAgentType agentType, CancellationToken cancellationToken = default);
}
