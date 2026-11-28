using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class AdminService : IAdminService
{
    private readonly ICurriculumRepository _curriculumRepository;
    private readonly IAiPromptVersionRepository _promptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdminService(
        ICurriculumRepository curriculumRepository,
        IAiPromptVersionRepository promptRepository,
        IUnitOfWork unitOfWork)
    {
        _curriculumRepository = curriculumRepository;
        _promptRepository = promptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task LogAuditActionAsync(
        string action,
        string entityType,
        string? entityId,
        string? summary,
        long? userId,
        CancellationToken cancellationToken = default)
    {
        var log = new AdminAuditLog
        {
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            ChangeSummary = summary,
            UserId = userId,
            OccurredAt = DateTimeOffset.UtcNow
        };

        await _promptRepository.LogAdminAuditAsync(log, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuditLog>> GetRecentAuditLogsAsync(int count = 50, CancellationToken cancellationToken = default) =>
        await _promptRepository.GetRecentAuditLogsAsync(Math.Clamp(count, 1, 500), cancellationToken);

    public async Task PublishTrackAsync(long trackId, long? userId, CancellationToken cancellationToken = default)
    {
        var track = await _curriculumRepository.GetTrackByIdAsync(trackId, cancellationToken);
        if (track == null)
        {
            throw new NotFoundException("LanguageTrack", trackId);
        }

        track.Status = PublicationStatus.Published;
        track.PublishedAt = DateTimeOffset.UtcNow;
        await _curriculumRepository.SaveTrackAsync(track, cancellationToken);

        await LogAuditActionAsync("Publish", "LanguageTrack", trackId.ToString(), $"Published track '{track.Name}'", userId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
