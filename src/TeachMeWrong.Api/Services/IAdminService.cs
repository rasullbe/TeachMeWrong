using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IAdminService
{
    Task LogAuditActionAsync(string action, string entityType, string? entityId, string? summary, long? userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminAuditLog>> GetRecentAuditLogsAsync(int count = 50, CancellationToken cancellationToken = default);
    Task PublishTrackAsync(long trackId, long? userId, CancellationToken cancellationToken = default);
}
