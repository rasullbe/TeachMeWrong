using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class ProjectEvaluationPipeline : IProjectEvaluationPipeline
{
    private readonly IProjectRepository _projectRepository;
    private readonly IAutomatedCodeChecker _codeChecker;
    private readonly IAiPromptVersionRepository _promptRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProjectEvaluationPipeline> _logger;

    public ProjectEvaluationPipeline(
        IProjectRepository projectRepository,
        IAutomatedCodeChecker codeChecker,
        IAiPromptVersionRepository promptRepository,
        IUnitOfWork unitOfWork,
        ILogger<ProjectEvaluationPipeline> logger)
    {
        _projectRepository = projectRepository;
        _codeChecker = codeChecker;
        _promptRepository = promptRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<FinalProjectEvaluation> EvaluateSubmissionAsync(long submissionId, CancellationToken cancellationToken = default)
    {
        var submission = await _projectRepository.GetSubmissionWithDetailsAsync(submissionId, cancellationToken);
        if (submission == null)
        {
            throw new NotFoundException("ProjectSubmission", submissionId);
        }

        _logger.LogInformation("Starting multi-stage evaluation pipeline for submission {SubmissionId}", submissionId);

        submission.Status = ProjectSubmissionStatus.UnderReview;
        await _projectRepository.SaveSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Stages 1-2: real AI project review is not wired yet. Never fabricate a passing review.
        var teacherPrompt = await _promptRepository.GetActivePromptAsync(PromptAgentType.Teacher, cancellationToken);
        var teacherReview = new ProjectReview
        {
            ProjectSubmissionId = submissionId,
            PromptVersionId = teacherPrompt?.AiPromptVersionId,
            Reviewer = ReviewerType.Teacher,
            ReviewPass = 1,
            Status = ReviewStatus.Pending,
            Summary = "AI teacher review is pending; no score has been assigned.",
            StartedAt = DateTimeOffset.UtcNow
        };
        await _projectRepository.SaveReviewAsync(teacherReview, cancellationToken);

        var examinerPrompt = await _promptRepository.GetActivePromptAsync(PromptAgentType.Examiner, cancellationToken);
        var examinerReview = new ProjectReview
        {
            ProjectSubmissionId = submissionId,
            PromptVersionId = examinerPrompt?.AiPromptVersionId,
            Reviewer = ReviewerType.Examiner,
            ReviewPass = 1,
            Status = ReviewStatus.Pending,
            Summary = "AI examiner review is pending; no score has been assigned.",
            StartedAt = DateTimeOffset.UtcNow
        };
        await _projectRepository.SaveReviewAsync(examinerReview, cancellationToken);

        // Stage 3: Automated Sandbox Checks
        var automatedCheckRun = await _codeChecker.ExecuteChecksAsync(submission, cancellationToken);
        await _projectRepository.SaveCheckRunAsync(automatedCheckRun, cancellationToken);

        // Stage 4: Final Evaluator Consolidation
        var finalEvaluatorPrompt = await _promptRepository.GetActivePromptAsync(PromptAgentType.FinalEvaluator, cancellationToken);

        // Without a verified sandbox and completed AI reviews, grant no score and no credit.
        var overallScore = 0m;
        const bool passed = false;

        var finalEvaluation = new FinalProjectEvaluation
        {
            ProjectSubmissionId = submissionId,
            FinalEvaluatorPromptVersionId = finalEvaluatorPrompt?.AiPromptVersionId,
            OverallScore = overallScore,
            Passed = passed,
            EvaluatedAt = DateTimeOffset.UtcNow,
            Summary = "Pending verification: no automated sandbox or AI review result is available. No score or credit was awarded."
        };

        // Populate criterion results based on rubric
        var rubric = submission.LearningProject?.Rubric;
        var criteria = rubric?.Criteria.ToList() ?? [];

        if (criteria.Count > 0)
        {
            foreach (var c in criteria)
            {
                finalEvaluation.CriterionResults.Add(new FinalCriterionResult
                {
                    RubricCriterionId = c.RubricCriterionId,
                    Score = 0m,
                    Feedback = "Not scored: verification is unavailable."
                });
            }
        }
        else
        {
            finalEvaluation.CriterionResults.Add(new FinalCriterionResult
            {
                RubricCriterionId = 1,
                Score = 0m,
                Feedback = "Not scored: verification is unavailable."
            });
        }

        await _projectRepository.SaveFinalEvaluationAsync(finalEvaluation, cancellationToken);

        submission.Status = ProjectSubmissionStatus.UnderReview;
        await _projectRepository.SaveSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Evaluation registered for submission {SubmissionId}. Status: {Status}; no verdict until verification is available.",
            submissionId,
            submission.Status);
        return finalEvaluation;
    }
}
