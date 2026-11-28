using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class AiPromptService : IAiPromptService
{
    private readonly IAiPromptVersionRepository _promptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AiPromptService(IAiPromptVersionRepository promptRepository, IUnitOfWork unitOfWork)
    {
        _promptRepository = promptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AiPromptVersion?> GetActivePromptAsync(PromptAgentType agentType, CancellationToken cancellationToken = default) =>
        await _promptRepository.GetActivePromptAsync(agentType, cancellationToken);

    public async Task<AiPromptVersion> CreatePromptVersionAsync(
        PromptAgentType agentType,
        string instructions,
        string? changeSummary,
        long? userId,
        bool setActive = true,
        CancellationToken cancellationToken = default)
    {
        var history = await _promptRepository.GetPromptHistoryAsync(agentType, cancellationToken);
        var maxVersion = history.Count > 0 ? history.Max(p => p.Version) : 0;

        if (setActive)
        {
            foreach (var p in history.Where(p => p.IsActive))
            {
                p.IsActive = false;
                await _promptRepository.UpdateAsync(p, cancellationToken);
            }
        }

        var newPrompt = new AiPromptVersion
        {
            AgentType = agentType,
            Version = maxVersion + 1,
            Instructions = instructions.Trim(),
            ChangeSummary = changeSummary,
            CreatedByUserId = userId,
            IsActive = setActive,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var saved = await _promptRepository.AddAsync(newPrompt, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return saved;
    }

    public async Task<IReadOnlyList<AiPromptVersion>> GetPromptHistoryAsync(PromptAgentType agentType, CancellationToken cancellationToken = default) =>
        await _promptRepository.GetPromptHistoryAsync(agentType, cancellationToken);
}
