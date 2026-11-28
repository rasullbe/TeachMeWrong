using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface ICurriculumRepository
{
    Task<IReadOnlyList<LanguageTrack>> GetAllTracksAsync(bool includeUnpublished = false, CancellationToken cancellationToken = default);
    Task<LanguageTrack?> GetTrackByIdAsync(long trackId, CancellationToken cancellationToken = default);
    Task<LanguageTrack?> GetTrackByLanguageAsync(Languages language, CancellationToken cancellationToken = default);
    Task<CourseModule?> GetModuleByIdAsync(long moduleId, CancellationToken cancellationToken = default);
    Task<Topic?> GetTopicByIdAsync(long topicId, CancellationToken cancellationToken = default);
    Task<Topic?> GetTopicWithDetailsAsync(long topicId, CancellationToken cancellationToken = default);
    Task<TopicProgress?> GetUserTopicProgressAsync(long userId, long topicId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TopicProgress>> GetUserAllProgressAsync(long userId, CancellationToken cancellationToken = default);
    Task SaveTrackAsync(LanguageTrack track, CancellationToken cancellationToken = default);
    Task SaveTopicProgressAsync(TopicProgress progress, CancellationToken cancellationToken = default);
}
