using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Services;

public class AutomatedCodeChecker : IAutomatedCodeChecker
{
    private readonly ILogger<AutomatedCodeChecker> _logger;

    public AutomatedCodeChecker(ILogger<AutomatedCodeChecker> logger)
    {
        _logger = logger;
    }

    public Task<AutomatedCheckRun> ExecuteChecksAsync(
        ProjectSubmission submission,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "No isolated build sandbox is configured for submission {SubmissionId}. Automated verdicts are withheld.",
            submission.ProjectSubmissionId);

        var now = DateTimeOffset.UtcNow;
        var run = new AutomatedCheckRun
        {
            ProjectSubmissionId = submission.ProjectSubmissionId,
            Status = ReviewStatus.Pending,
            StartedAt = now,
            CompletedAt = now,
            BuildPassed = false,
            TestsPassed = false,
            ExecutionLogStorageKey = $"sandbox-logs/{submission.ProjectSubmissionId}-{now.ToUnixTimeSeconds()}.log"
        };

        run.Results.Add(new AutomatedCheckResult
        {
            CheckName = "Build Verification",
            Passed = false,
            Details = "Not executed: no isolated sandbox is configured.",
            DurationMs = 0
        });

        run.Results.Add(new AutomatedCheckResult
        {
            CheckName = "Unit & Integration Test Suite",
            Passed = false,
            Details = "Not executed: no isolated sandbox is configured.",
            DurationMs = 0
        });

        run.Results.Add(new AutomatedCheckResult
        {
            CheckName = "Static Analysis & SOLID Conformance",
            Passed = false,
            Details = "Not executed: no isolated sandbox is configured.",
            DurationMs = 0
        });

        return Task.FromResult(run);
    }
}
