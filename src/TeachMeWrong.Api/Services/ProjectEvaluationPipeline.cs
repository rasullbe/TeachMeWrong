using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class ProjectEvaluationPipeline : IProjectEvaluationPipeline
{
    private const decimal PassingScore = 70m;
    private const int ProjectCompletionXp = 250;

    private readonly IProjectRepository _projectRepository;
    private readonly IAutomatedCodeChecker _codeChecker;
    private readonly IAiPromptVersionRepository _promptRepository;
    private readonly IGamificationService _gamification;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProjectEvaluationPipeline> _logger;

    public ProjectEvaluationPipeline(
        IProjectRepository projectRepository,
        IAutomatedCodeChecker codeChecker,
        IAiPromptVersionRepository promptRepository,
        IGamificationService gamification,
        IUnitOfWork unitOfWork,
        ILogger<ProjectEvaluationPipeline> logger)
    {
        _projectRepository = projectRepository;
        _codeChecker = codeChecker;
        _promptRepository = promptRepository;
        _gamification = gamification;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<FinalProjectEvaluation> EvaluateSubmissionAsync(long submissionId, CancellationToken cancellationToken = default)
    {
        var submission = await _projectRepository.GetSubmissionWithDetailsAsync(submissionId, cancellationToken)
                         ?? throw new NotFoundException("ProjectSubmission", submissionId);

        _logger.LogInformation("Starting multi-stage evaluation pipeline for submission {SubmissionId}", submissionId);

        submission.Status = ProjectSubmissionStatus.UnderReview;
        await _projectRepository.SaveSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Real AI project reviews are not wired yet. Reserve the two required review slots,
        // but never invent a completed review or a passing score.
        await EnsurePendingReviewAsync(submission, ReviewerType.Teacher, cancellationToken);
        await EnsurePendingReviewAsync(submission, ReviewerType.Examiner, cancellationToken);

        var automatedRun = await _codeChecker.ExecuteChecksAsync(submission, cancellationToken);
        await _projectRepository.SaveCheckRunAsync(automatedRun, cancellationToken);

        var requiredReviews = submission.Reviews
            .Where(r => r.ReviewPass == 1 && r.Reviewer is ReviewerType.Teacher or ReviewerType.Examiner)
            .ToList();
        var reviewsComplete = requiredReviews.Count == 2 &&
                              requiredReviews.All(r => r.Status == ReviewStatus.Completed && r.Score.HasValue);

        var criticalResults = automatedRun.Results.Where(r => r.IsCritical).ToList();
        var automatedPassed = automatedRun.Status == ReviewStatus.Completed &&
                              automatedRun.BuildPassed == true &&
                              automatedRun.TestsPassed == true &&
                              criticalResults.Count >= 2 &&
                              criticalResults.All(r => r.Passed);

        var overallScore = reviewsComplete && automatedPassed
            ? Math.Round(requiredReviews.Average(r => r.Score!.Value), 2)
            : 0m;
        var passed = reviewsComplete && automatedPassed && overallScore >= PassingScore;

        var finalEvaluatorPrompt = await _promptRepository.GetActivePromptAsync(PromptAgentType.FinalEvaluator, cancellationToken);
        var summary = BuildSummary(automatedPassed, reviewsComplete, passed);

        var finalEvaluation = new FinalProjectEvaluation
        {
            ProjectSubmissionId = submissionId,
            FinalEvaluatorPromptVersionId = finalEvaluatorPrompt?.AiPromptVersionId,
            OverallScore = overallScore,
            Passed = passed,
            EvaluatedAt = DateTimeOffset.UtcNow,
            Summary = summary
        };

        // Only real, completed review scores may produce criterion rows. Pending checks get
        // explicit zero rows so no caller mistakes them for a verdict.
        if (!passed)
        {
            foreach (var criterion in submission.LearningProject?.Rubric?.Criteria ?? [])
            {
                finalEvaluation.CriterionResults.Add(new FinalCriterionResult
                {
                    RubricCriterionId = criterion.RubricCriterionId,
                    Score = 0m,
                    Feedback = "Not scored: verification and reviews are incomplete."
                });
            }
        }

        await _projectRepository.SaveFinalEvaluationAsync(finalEvaluation, cancellationToken);

        if (passed)
        {
            submission.Status = ProjectSubmissionStatus.Passed;
            await _gamification.AwardExperienceAsync(
                submission.UserId,
                ProjectCompletionXp,
                ExperienceAwardSource.ProjectEvaluation,
                submission.ProjectSubmissionId,
                "Passed project evaluation",
                cancellationToken);
            await _gamification.CheckAndAwardAchievementsAsync(submission.UserId, cancellationToken);
        }

        await _projectRepository.SaveSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Evaluation registered for submission {SubmissionId}. Passed: {Passed}; automated: {Automated}; reviews complete: {ReviewsComplete}",
            submissionId,
            passed,
            automatedPassed,
            reviewsComplete);

        return finalEvaluation;
    }

    private async Task EnsurePendingReviewAsync(
        ProjectSubmission submission,
        ReviewerType reviewer,
        CancellationToken cancellationToken)
    {
        if (submission.Reviews.Any(r => r.Reviewer == reviewer && r.ReviewPass == 1))
        {
            return;
        }

        var prompt = await _promptRepository.GetActivePromptAsync(
            reviewer == ReviewerType.Teacher ? PromptAgentType.Teacher : PromptAgentType.Examiner,
            cancellationToken);

        await _projectRepository.SaveReviewAsync(new ProjectReview
        {
            ProjectSubmissionId = submission.ProjectSubmissionId,
            PromptVersionId = prompt?.AiPromptVersionId,
            Reviewer = reviewer,
            ReviewPass = 1,
            Status = ReviewStatus.Pending,
            Summary = reviewer == ReviewerType.Teacher
                ? "AI teacher review is pending; no score has been assigned."
                : "AI examiner review is pending; no score has been assigned.",
            StartedAt = DateTimeOffset.UtcNow
        }, cancellationToken);
    }

    private static string BuildSummary(bool automatedPassed, bool reviewsComplete, bool passed)
    {
        if (passed)
        {
            return "Automated checks passed and both required reviews are complete.";
        }

        var blockers = new List<string>();
        if (!automatedPassed)
        {
            blockers.Add("automated checks did not pass");
        }

        if (!reviewsComplete)
        {
            blockers.Add("required reviews are not complete");
        }

        if (blockers.Count == 0)
        {
            blockers.Add("the score is below the passing threshold");
        }

        return $"No verdict: {string.Join("; ", blockers)}. No score or credit was awarded.";
    }
}
