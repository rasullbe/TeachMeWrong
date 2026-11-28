using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface ICurriculumService
{
    Task<IReadOnlyList<LanguageTrack>> GetTracksAsync(bool includeUnpublished = false, CancellationToken cancellationToken = default);
    Task<LanguageTrack> GetTrackByIdAsync(long trackId, CancellationToken cancellationToken = default);
    Task<Topic> GetTopicDetailsAsync(long topicId, CancellationToken cancellationToken = default);
    Task<bool> CanAccessTopicAsync(long userId, long topicId, CancellationToken cancellationToken = default);
    Task<TopicProgress> GetOrCreateTopicProgressAsync(long userId, long topicId, CancellationToken cancellationToken = default);
    Task UpdateTopicProgressAsync(
        long userId,
        long topicId,
        decimal score,
        bool allowMastery = true,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TopicProgress>> GetUserProgressListAsync(long userId, CancellationToken cancellationToken = default);
}
