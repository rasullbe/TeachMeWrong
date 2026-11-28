using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IProjectRepository : IRepository<LearningProject>
{
    Task<LearningProject?> GetProjectWithDetailsAsync(long projectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearningProject>> GetProjectsByModuleAsync(long moduleId, CancellationToken cancellationToken = default);
    Task<ProjectSubmission?> GetSubmissionWithDetailsAsync(long submissionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectSubmission>> GetUserSubmissionsAsync(
        long userId,
        long projectId,
        CancellationToken cancellationToken = default);
    Task<ProjectSubmission> SaveSubmissionAsync(ProjectSubmission submission, CancellationToken cancellationToken = default);
    Task SaveReviewAsync(ProjectReview review, CancellationToken cancellationToken = default);
    Task SaveCheckRunAsync(AutomatedCheckRun run, CancellationToken cancellationToken = default);
    Task SaveFinalEvaluationAsync(FinalProjectEvaluation evaluation, CancellationToken cancellationToken = default);
}
