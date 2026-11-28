using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _context.Users.CountAsync(cancellationToken);
        var activeUsers = await _context.Users.CountAsync(u => u.IsActive, cancellationToken);
        var totalTracks = await _context.LanguageTracks.CountAsync(cancellationToken);

        var totalExercisesCompleted = await _context.ExerciseAttempts
            .CountAsync(a => a.Status == ExerciseAttemptStatus.Assessed && a.Assessments.Any(x => x.Passed), cancellationToken);

        var avgScore = await _context.ExerciseAssessments
            .AverageAsync(a => (decimal?)a.Score, cancellationToken) ?? 0;

        var totalSubmissions = await _context.ProjectSubmissions.CountAsync(cancellationToken);
        var passedSubmissions = await _context.ProjectSubmissions
            .CountAsync(s => s.Status == ProjectSubmissionStatus.Passed, cancellationToken);

        var passRate = totalSubmissions > 0
            ? Math.Round(((decimal)passedSubmissions / totalSubmissions) * 100m, 2)
            : 0m;

        var totalAiOperations = await _context.AiOperationLogs.CountAsync(cancellationToken);
        var totalAiCost = await _context.AiOperationLogs
            .SumAsync(l => (decimal?)l.Cost, cancellationToken) ?? 0m;

        var tracks = await _context.LanguageTracks
            .Include(t => t.Modules)
                .ThenInclude(m => m.Topics)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var trackStats = new List<TrackCompletionStatDto>();
        foreach (var t in tracks)
        {
            var topicCount = t.Modules.Sum(m => m.Topics.Count);
            var topicIds = t.Modules.SelectMany(m => m.Topics.Select(tp => tp.TopicId)).ToList();

            var enrolledUsers = await _context.TopicProgresses
                .Where(p => topicIds.Contains(p.TopicId))
                .Select(p => p.UserId)
                .Distinct()
                .CountAsync(cancellationToken);

            var completedCount = await _context.TopicProgresses
                .CountAsync(p => topicIds.Contains(p.TopicId) && p.Status == LearningProgressStatus.Mastered, cancellationToken);

            var completionRate = (enrolledUsers > 0 && topicCount > 0)
                ? Math.Round(((decimal)completedCount / (enrolledUsers * topicCount)) * 100m, 2)
                : 0m;

            trackStats.Add(new TrackCompletionStatDto
            {
                TrackName = t.Name,
                Language = t.Language,
                TotalTopics = topicCount,
                EnrolledUsers = enrolledUsers,
                CompletionRate = completionRate
            });
        }

        return new AnalyticsSummaryDto
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            TotalTracks = totalTracks,
            TotalExercisesCompleted = totalExercisesCompleted,
            AverageExerciseScore = Math.Round(avgScore, 2),
            TotalProjectsSubmitted = totalSubmissions,
            ProjectPassRatePercentage = passRate,
            TotalAiOperations = totalAiOperations,
            TotalAiCostUsd = Math.Round(totalAiCost, 4),
            TrackStats = trackStats
        };
    }
}
