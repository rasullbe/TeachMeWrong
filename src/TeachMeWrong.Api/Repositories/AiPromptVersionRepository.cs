using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class AiPromptVersionRepository : Repository<AiPromptVersion>, IAiPromptVersionRepository
{
    public AiPromptVersionRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<AiPromptVersion?> GetActivePromptAsync(PromptAgentType agentType, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(p => p.AgentType == agentType && p.IsActive)
            .OrderByDescending(p => p.Version)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<AiPromptVersion>> GetPromptHistoryAsync(PromptAgentType agentType, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(p => p.AgentType == agentType)
            .OrderByDescending(p => p.Version)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task LogAiOperationAsync(AiOperationLog log, CancellationToken cancellationToken = default)
    {
        log.OccurredAt = DateTimeOffset.UtcNow;
        await DbContext.AiOperationLogs.AddAsync(log, cancellationToken);
    }

    public async Task LogAdminAuditAsync(AdminAuditLog log, CancellationToken cancellationToken = default)
    {
        log.OccurredAt = DateTimeOffset.UtcNow;
        await DbContext.AdminAuditLogs.AddAsync(log, cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetRecentAuditLogsAsync(int count = 50, CancellationToken cancellationToken = default) =>
        await DbContext.AdminAuditLogs
            .OrderByDescending(l => l.OccurredAt)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
}
