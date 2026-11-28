using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IProjectService
{
    Task<IReadOnlyList<LearningProject>> GetProjectsByModuleAsync(long moduleId, CancellationToken cancellationToken = default);
    Task<LearningProject> GetProjectDetailsAsync(long projectId, CancellationToken cancellationToken = default);
    Task<ProjectSubmission> SubmitProjectAsync(long projectId, long userId, string repositoryUrl, CancellationToken cancellationToken = default);
    Task<ProjectSubmission> SubmitProjectWithCodeAsync(long projectId, long userId, ProjectCodeSubmissionDto code, CancellationToken cancellationToken = default);
    Task<ProjectSubmission> GetSubmissionAsync(long submissionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectSubmission>> GetUserSubmissionsAsync(long userId, long projectId, CancellationToken cancellationToken = default);
}
