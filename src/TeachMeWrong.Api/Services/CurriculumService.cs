using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class CurriculumService : ICurriculumService
{
    private readonly ICurriculumRepository _curriculumRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public CurriculumService(
        ICurriculumRepository curriculumRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _curriculumRepository = curriculumRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<LanguageTrack>> GetTracksAsync(
        bool includeUnpublished = false,
        CancellationToken cancellationToken = default)
    {
        if (includeUnpublished && !_currentUserService.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can view unpublished tracks.");
        }

        return await _curriculumRepository.GetAllTracksAsync(includeUnpublished, cancellationToken);
    }

    public async Task<LanguageTrack> GetTrackByIdAsync(long trackId, CancellationToken cancellationToken = default)
    {
        var track = await _curriculumRepository.GetTrackByIdAsync(trackId, cancellationToken);
        if (track == null || (track.Status != PublicationStatus.Published && !_currentUserService.IsAdmin))
        {
            throw new NotFoundException("LanguageTrack", trackId);
        }
        return track;
    }

    public async Task<Topic> GetTopicDetailsAsync(long topicId, CancellationToken cancellationToken = default)
    {
        var topic = await _curriculumRepository.GetTopicWithDetailsAsync(topicId, cancellationToken);
        if (topic == null || (topic.Status != PublicationStatus.Published && !_currentUserService.IsAdmin))
        {
            throw new NotFoundException("Topic", topicId);
        }
        return topic;
    }

    public async Task<bool> CanAccessTopicAsync(long userId, long topicId, CancellationToken cancellationToken = default)
    {
        var topic = await _curriculumRepository.GetTopicWithDetailsAsync(topicId, cancellationToken);
        if (topic == null || (topic.Status != PublicationStatus.Published && !_currentUserService.IsAdmin))
        {
            throw new NotFoundException("Topic", topicId);
        }

        if (topic.Prerequisites.Count == 0)
        {
            return true;
        }

        var userProgressList = await _curriculumRepository.GetUserAllProgressAsync(userId, cancellationToken);
        var completedTopicIds = userProgressList
            .Where(p => p.Status is LearningProgressStatus.Mastered)
            .Select(p => p.TopicId)
            .ToHashSet();

        return topic.Prerequisites.All(p => completedTopicIds.Contains(p.PrerequisiteTopicId));
    }

    public async Task<TopicProgress> GetOrCreateTopicProgressAsync(long userId, long topicId, CancellationToken cancellationToken = default)
    {
        var progress = await _curriculumRepository.GetUserTopicProgressAsync(userId, topicId, cancellationToken);
        if (progress != null)
        {
            return progress;
        }

        progress = new TopicProgress
        {
            UserId = userId,
            TopicId = topicId,
            Status = LearningProgressStatus.InProgress,
            MasteryScore = 0,
            StartedAt = DateTimeOffset.UtcNow,
            LastActivityAt = DateTimeOffset.UtcNow
        };

        await _curriculumRepository.SaveTopicProgressAsync(progress, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return progress;
    }

    public async Task UpdateTopicProgressAsync(
        long userId,
        long topicId,
        decimal score,
        bool allowMastery = true,
        CancellationToken cancellationToken = default)
    {
        var topic = await _curriculumRepository.GetTopicByIdAsync(topicId, cancellationToken);
        if (topic == null)
        {
            throw new NotFoundException("Topic", topicId);
        }

        var progress = await GetOrCreateTopicProgressAsync(userId, topicId, cancellationToken);
        progress.LastActivityAt = DateTimeOffset.UtcNow;
        if (score > progress.MasteryScore)
        {
            progress.MasteryScore = score;
        }

        if (progress.Status == LearningProgressStatus.Mastered)
        {
            await _curriculumRepository.SaveTopicProgressAsync(progress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        if (allowMastery && progress.MasteryScore >= topic.MasteryThreshold)
        {
            progress.Status = LearningProgressStatus.Mastered;
            progress.MasteredAt ??= DateTimeOffset.UtcNow;
        }
        else if (progress.MasteryScore >= 60 && progress.MasteryScore < topic.MasteryThreshold)
        {
            progress.Status = LearningProgressStatus.NeedsReview;
        }
        else
        {
            progress.Status = LearningProgressStatus.InProgress;
        }

        await _curriculumRepository.SaveTopicProgressAsync(progress, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TopicProgress>> GetUserProgressListAsync(long userId, CancellationToken cancellationToken = default) =>
        await _curriculumRepository.GetUserAllProgressAsync(userId, cancellationToken);
}
