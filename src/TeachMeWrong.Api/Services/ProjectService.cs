using System.Net;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProjectEvaluationPipeline _evaluationPipeline;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(
        IProjectRepository projectRepository,
        IProjectEvaluationPipeline evaluationPipeline,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _evaluationPipeline = evaluationPipeline;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<LearningProject>> GetProjectsByModuleAsync(long moduleId, CancellationToken cancellationToken = default) =>
        await _projectRepository.GetProjectsByModuleAsync(moduleId, cancellationToken);

    public async Task<LearningProject> GetProjectDetailsAsync(long projectId, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetProjectWithDetailsAsync(projectId, cancellationToken);
        if (project == null ||
            (project.Status != PublicationStatus.Published && !_currentUserService.IsAdmin))
        {
            throw new NotFoundException("LearningProject", projectId);
        }
        return project;
    }

    public async Task<ProjectSubmission> SubmitProjectAsync(long projectId, long userId, string repositoryUrl, CancellationToken cancellationToken = default)
    {
        var url = repositoryUrl?.Trim() ?? string.Empty;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            url.Length > 500 ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !string.IsNullOrEmpty(uri.UserInfo) ||
            string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
            (IPAddress.TryParse(uri.Host, out var ip) && IsInternalIp(ip)))
        {
            throw new ValidationException(
                "Repository URL must be a public HTTPS URL without embedded credentials.");
        }

        var project = await GetProjectDetailsAsync(projectId, cancellationToken);

        var submission = new ProjectSubmission
        {
            LearningProjectId = projectId,
            UserId = userId,
            RepositoryUrl = url,
            Status = ProjectSubmissionStatus.Submitted,
            SubmittedAt = DateTimeOffset.UtcNow
        };

        return await PersistAndEvaluateAsync(submission, cancellationToken);
    }

    public async Task<ProjectSubmission> SubmitProjectWithCodeAsync(
        long projectId,
        long userId,
        ProjectCodeSubmissionDto code,
        CancellationToken cancellationToken = default)
    {
        if (code == null || string.IsNullOrWhiteSpace(code.Language) || string.IsNullOrWhiteSpace(code.Code))
        {
            throw new ValidationException("Language and source code are required for automated project checks.");
        }

        // Same publication/visibility rules as a repository submission.
        await GetProjectDetailsAsync(projectId, cancellationToken);

        var submission = new ProjectSubmission
        {
            LearningProjectId = projectId,
            UserId = userId,
            Language = code.Language.Trim().ToLowerInvariant(),
            SourceCode = code.Code,
            TestStdin = code.TestStdin,
            ExpectedStdout = code.ExpectedStdout,
            TimeoutMs = code.TimeoutMs,
            Status = ProjectSubmissionStatus.Submitted,
            SubmittedAt = DateTimeOffset.UtcNow
        };

        return await PersistAndEvaluateAsync(submission, cancellationToken);
    }

    private async Task<ProjectSubmission> PersistAndEvaluateAsync(
        ProjectSubmission submission,
        CancellationToken cancellationToken)
    {
        var savedSubmission = await _projectRepository.SaveSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Run multi-stage evaluation pipeline
        await _evaluationPipeline.EvaluateSubmissionAsync(savedSubmission.ProjectSubmissionId, cancellationToken);

        var evaluatedSubmission = await _projectRepository.GetSubmissionWithDetailsAsync(savedSubmission.ProjectSubmissionId, cancellationToken);
        return evaluatedSubmission ?? savedSubmission;
    }

    public async Task<ProjectSubmission> GetSubmissionAsync(long submissionId, CancellationToken cancellationToken = default)
    {
        var submission = await _projectRepository.GetSubmissionWithDetailsAsync(submissionId, cancellationToken);
        if (submission == null)
        {
            throw new NotFoundException("ProjectSubmission", submissionId);
        }

        if (_currentUserService.UserId != submission.UserId && !_currentUserService.IsAdmin)
        {
            throw new NotFoundException("ProjectSubmission", submissionId);
        }

        return submission;
    }

    public async Task<IReadOnlyList<ProjectSubmission>> GetUserSubmissionsAsync(long userId, long projectId, CancellationToken cancellationToken = default) =>
        await _projectRepository.GetUserSubmissionsAsync(userId, projectId, cancellationToken);

    private static bool IsInternalIp(IPAddress ip)
    {
        if (ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal)
        {
            return true;
        }

        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
        {
            ip = ip.MapToIPv4();
        }

        if (ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
        {
            return true;
        }

        var b = ip.GetAddressBytes();
        return b[0] == 0 ||
               b[0] == 10 ||
               b[0] == 127 ||
               (b[0] == 100 && b[1] >= 64 && b[1] <= 127) ||
               (b[0] == 169 && b[1] == 254) ||
               (b[0] == 172 && b[1] >= 16 && b[1] <= 31) ||
               (b[0] == 192 && b[1] == 168);
    }
}
