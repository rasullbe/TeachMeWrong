using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class ExerciseRepository : Repository<Exercise>, IExerciseRepository
{
    public ExerciseRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Exercise?> GetExerciseWithRubricAsync(long exerciseId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(e => e.Rubric)
                .ThenInclude(r => r!.Criteria)
            .Include(e => e.Topic)
            .FirstOrDefaultAsync(e => e.ExerciseId == exerciseId, cancellationToken);

    public async Task<IReadOnlyList<Exercise>> GetExercisesByTopicAsync(long topicId, CancellationToken cancellationToken = default) =>
        await DbSet
            .Where(e => e.TopicId == topicId && e.IsPublished)
            .Include(e => e.Rubric)
                .ThenInclude(r => r!.Criteria)
            .OrderBy(e => e.Order)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<ExerciseAttempt?> GetAttemptWithAssessmentsAsync(long attemptId, CancellationToken cancellationToken = default) =>
        await DbContext.ExerciseAttempts
            .Include(a => a.Exercise)
                .ThenInclude(e => e!.Rubric)
                    .ThenInclude(r => r!.Criteria)
            .Include(a => a.Assessments)
                .ThenInclude(asmt => asmt.CriterionResults)
            .Include(a => a.Assessments)
                .ThenInclude(asmt => asmt.Findings)
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.ExerciseAttemptId == attemptId, cancellationToken);

    public async Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsByExerciseAsync(
        long userId,
        long exerciseId,
        CancellationToken cancellationToken = default) =>
        await DbContext.ExerciseAttempts
            .Include(a => a.Assessments)
                .ThenInclude(asmt => asmt.CriterionResults)
                    .ThenInclude(result => result.RubricCriterion)
            .Include(a => a.Assessments)
                .ThenInclude(asmt => asmt.Findings)
            .AsSplitQuery()
            .Where(a => a.UserId == userId && a.ExerciseId == exerciseId)
            .OrderByDescending(a => a.AttemptNumber)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ExerciseAttempt>> GetUserAttemptsByTopicAsync(
        long userId,
        long topicId,
        CancellationToken cancellationToken = default) =>
        await DbContext.ExerciseAttempts
            .Include(a => a.Exercise)
            .Include(a => a.Assessments)
                .ThenInclude(asmt => asmt.Findings)
            .Where(a => a.UserId == userId && a.Exercise != null && a.Exercise.TopicId == topicId)
            .OrderByDescending(a => a.SubmittedAt)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<ExerciseAttempt> SaveAttemptAsync(ExerciseAttempt attempt, CancellationToken cancellationToken = default)
    {
        if (attempt.ExerciseAttemptId == 0)
        {
            var maxAttempt = await DbContext.ExerciseAttempts
                .Where(a => a.UserId == attempt.UserId && a.ExerciseId == attempt.ExerciseId)
                .MaxAsync(a => (int?)a.AttemptNumber, cancellationToken) ?? 0;

            attempt.AttemptNumber = maxAttempt + 1;
            attempt.StartedAt = DateTimeOffset.UtcNow;
            var entry = await DbContext.ExerciseAttempts.AddAsync(attempt, cancellationToken);
            return entry.Entity;
        }

        DbContext.ExerciseAttempts.Update(attempt);
        return attempt;
    }

    public async Task<ExerciseAssessment> SaveAssessmentAsync(ExerciseAssessment assessment, CancellationToken cancellationToken = default)
    {
        if (assessment.ExerciseAssessmentId == 0)
        {
            assessment.AssessedAt = DateTimeOffset.UtcNow;
            var entry = await DbContext.ExerciseAssessments.AddAsync(assessment, cancellationToken);
            return entry.Entity;
        }

        DbContext.ExerciseAssessments.Update(assessment);
        return assessment;
    }
}
