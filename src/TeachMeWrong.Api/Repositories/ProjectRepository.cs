using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class ProjectRepository : Repository<LearningProject>, IProjectRepository
{
    public ProjectRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<LearningProject?> GetProjectWithDetailsAsync(long projectId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(p => p.Requirements)
            .Include(p => p.Rubric)
                .ThenInclude(r => r!.Criteria)
            .Include(p => p.CourseModule)
                .ThenInclude(m => m!.LanguageTrack)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.LearningProjectId == projectId, cancellationToken);

    public async Task<IReadOnlyList<LearningProject>> GetProjectsByModuleAsync(long moduleId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(p => p.Requirements)
            .Where(p => p.CourseModuleId == moduleId && p.Status == PublicationStatus.Published)
            .OrderBy(p => p.Order)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<ProjectSubmission?> GetSubmissionWithDetailsAsync(long submissionId, CancellationToken cancellationToken = default) =>
        await DbContext.ProjectSubmissions
            .Include(s => s.LearningProject)
                .ThenInclude(p => p!.Requirements)
            .Include(s => s.LearningProject)
                .ThenInclude(p => p!.Rubric)
                    .ThenInclude(r => r!.Criteria)
            .Include(s => s.Reviews)
                .ThenInclude(r => r.Findings)
            .Include(s => s.AutomatedCheckRuns)
                .ThenInclude(r => r.Results)
            .Include(s => s.FinalEvaluations)
                .ThenInclude(e => e.CriterionResults)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.ProjectSubmissionId == submissionId, cancellationToken);

    public async Task<IReadOnlyList<ProjectSubmission>> GetUserSubmissionsAsync(
        long userId,
        long projectId,
        CancellationToken cancellationToken = default) =>
        await DbContext.ProjectSubmissions
            .Include(s => s.FinalEvaluations)
            .Where(s => s.UserId == userId && s.LearningProjectId == projectId)
            .OrderByDescending(s => s.SubmissionNumber)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<ProjectSubmission> SaveSubmissionAsync(ProjectSubmission submission, CancellationToken cancellationToken = default)
    {
        if (submission.ProjectSubmissionId == 0)
        {
            var maxNumber = await DbContext.ProjectSubmissions
                .Where(s => s.UserId == submission.UserId && s.LearningProjectId == submission.LearningProjectId)
                .MaxAsync(s => (int?)s.SubmissionNumber, cancellationToken) ?? 0;

            submission.SubmissionNumber = maxNumber + 1;
            submission.SubmittedAt = DateTimeOffset.UtcNow;
            var entry = await DbContext.ProjectSubmissions.AddAsync(submission, cancellationToken);
            return entry.Entity;
        }

        DbContext.ProjectSubmissions.Update(submission);
        return submission;
    }

    public async Task SaveReviewAsync(ProjectReview review, CancellationToken cancellationToken = default)
    {
        if (review.ProjectReviewId == 0)
        {
            await DbContext.ProjectReviews.AddAsync(review, cancellationToken);
        }
        else
        {
            DbContext.ProjectReviews.Update(review);
        }
    }

    public async Task SaveCheckRunAsync(AutomatedCheckRun run, CancellationToken cancellationToken = default)
    {
        if (run.AutomatedCheckRunId == 0)
        {
            await DbContext.AutomatedCheckRuns.AddAsync(run, cancellationToken);
        }
        else
        {
            DbContext.AutomatedCheckRuns.Update(run);
        }
    }

    public async Task SaveFinalEvaluationAsync(FinalProjectEvaluation evaluation, CancellationToken cancellationToken = default)
    {
        if (evaluation.FinalProjectEvaluationId == 0)
        {
            await DbContext.FinalProjectEvaluations.AddAsync(evaluation, cancellationToken);
        }
        else
        {
            DbContext.FinalProjectEvaluations.Update(evaluation);
        }
    }
}
