using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class CurriculumRepository : ICurriculumRepository
{
    private readonly AppDbContext _context;

    public CurriculumRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LanguageTrack>> GetAllTracksAsync(bool includeUnpublished = false, CancellationToken cancellationToken = default)
    {
        var query = _context.LanguageTracks
            .Include(t => t.Modules.OrderBy(m => m.Order))
                .ThenInclude(m => m.Topics.OrderBy(tp => tp.Order))
            .AsSplitQuery()
            .AsNoTracking();

        if (!includeUnpublished)
        {
            query = query.Where(t => t.Status == PublicationStatus.Published);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<LanguageTrack?> GetTrackByIdAsync(long trackId, CancellationToken cancellationToken = default) =>
        await _context.LanguageTracks
            .Include(t => t.Modules.OrderBy(m => m.Order))
                .ThenInclude(m => m.Topics.OrderBy(tp => tp.Order))
            .Include(t => t.Modules)
                .ThenInclude(m => m.Projects)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.LanguageTrackId == trackId, cancellationToken);

    public async Task<LanguageTrack?> GetTrackByLanguageAsync(Languages language, CancellationToken cancellationToken = default) =>
        await _context.LanguageTracks
            .Include(t => t.Modules.OrderBy(m => m.Order))
                .ThenInclude(m => m.Topics.OrderBy(tp => tp.Order))
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Language == language, cancellationToken);

    public async Task<CourseModule?> GetModuleByIdAsync(long moduleId, CancellationToken cancellationToken = default) =>
        await _context.CourseModules
            .Include(m => m.Topics.OrderBy(t => t.Order))
            .Include(m => m.Projects)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.CourseModuleId == moduleId, cancellationToken);

    public async Task<Topic?> GetTopicByIdAsync(long topicId, CancellationToken cancellationToken = default) =>
        await _context.Topics
            .FirstOrDefaultAsync(t => t.TopicId == topicId, cancellationToken);

    public async Task<Topic?> GetTopicWithDetailsAsync(long topicId, CancellationToken cancellationToken = default) =>
        await _context.Topics
            .Include(t => t.Objectives)
            .Include(t => t.Prerequisites)
                .ThenInclude(p => p.PrerequisiteTopic)
            .Include(t => t.Materials)
            .Include(t => t.Exercises)
            .Include(t => t.CourseModule)
                .ThenInclude(m => m!.LanguageTrack)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.TopicId == topicId, cancellationToken);

    public async Task<TopicProgress?> GetUserTopicProgressAsync(long userId, long topicId, CancellationToken cancellationToken = default) =>
        await _context.TopicProgresses
            .FirstOrDefaultAsync(p => p.UserId == userId && p.TopicId == topicId, cancellationToken);

    public async Task<IReadOnlyList<TopicProgress>> GetUserAllProgressAsync(long userId, CancellationToken cancellationToken = default) =>
        await _context.TopicProgresses
            .Include(p => p.Topic)
            .Where(p => p.UserId == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task SaveTrackAsync(LanguageTrack track, CancellationToken cancellationToken = default)
    {
        if (track.LanguageTrackId == 0)
        {
            await _context.LanguageTracks.AddAsync(track, cancellationToken);
        }
        else
        {
            _context.LanguageTracks.Update(track);
        }
    }

    public async Task SaveTopicProgressAsync(TopicProgress progress, CancellationToken cancellationToken = default)
    {
        if (progress.TopicProgressId == 0)
        {
            await _context.TopicProgresses.AddAsync(progress, cancellationToken);
        }
        else
        {
            _context.TopicProgresses.Update(progress);
        }
    }
}
