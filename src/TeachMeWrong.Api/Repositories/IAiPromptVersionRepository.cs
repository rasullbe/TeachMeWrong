using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IAiPromptVersionRepository : IRepository<AiPromptVersion>
{
    Task<AiPromptVersion?> GetActivePromptAsync(PromptAgentType agentType, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AiPromptVersion>> GetPromptHistoryAsync(PromptAgentType agentType, CancellationToken cancellationToken = default);
    Task LogAiOperationAsync(AiOperationLog log, CancellationToken cancellationToken = default);
    Task LogAdminAuditAsync(AdminAuditLog log, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetRecentAuditLogsAsync(int count = 50, CancellationToken cancellationToken = default);
}
