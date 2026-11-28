using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Services;

public class AutomatedCodeChecker : IAutomatedCodeChecker
{
    private readonly ICodeExecutionService _executor;
    private readonly ILogger<AutomatedCodeChecker> _logger;

    public AutomatedCodeChecker(
        ICodeExecutionService executor,
        ILogger<AutomatedCodeChecker> logger)
    {
        _executor = executor;
        _logger = logger;
    }

    public async Task<AutomatedCheckRun> ExecuteChecksAsync(
        ProjectSubmission submission,
        CancellationToken cancellationToken = default)
    {
        var startedAt = DateTimeOffset.UtcNow;
        var run = new AutomatedCheckRun
        {
            ProjectSubmissionId = submission.ProjectSubmissionId,
            Status = ReviewStatus.Pending,
            StartedAt = startedAt,
            BuildPassed = false,
            TestsPassed = false,
        };

        if (string.IsNullOrWhiteSpace(submission.SourceCode) || string.IsNullOrWhiteSpace(submission.Language))
        {
            AddResult(run, "Build Verification", false, true, 0,
                "Not executed: the submission contains no source code and language for the executor.");
            AddResult(run, "Unit & Integration Test Suite", false, true, 0,
                "Not executed: the submission contains no runnable code or expected output.");
            AddResult(run, "Static Analysis & SOLID Conformance", false, false, 0,
                "Not executed: no static analyzer is configured; this check is informational only.");
            run.CompletedAt = startedAt;

            _logger.LogWarning(
                "Automated checks withheld for submission {SubmissionId}: no runnable code was supplied",
                submission.ProjectSubmissionId);
            return run;
        }

        try
        {
            var result = await _executor.ExecuteAsync(
                submission.UserId,
                new ExecuteCodeRequestDto
                {
                    Language = submission.Language,
                    Code = submission.SourceCode,
                    Stdin = submission.TestStdin,
                    TimeoutMs = submission.TimeoutMs > 0 ? submission.TimeoutMs : 10_000,
                },
                cancellationToken);

            run.CodeExecutionRunId = result.CodeExecutionRunId;
            run.ExecutionLogStorageKey = result.CodeExecutionRunId > 0
                ? $"db://CodeExecutionRuns/{result.CodeExecutionRunId}"
                : null;

            var durationMs = (int)Math.Clamp(result.DurationMs, 0, int.MaxValue);
            var succeeded = string.Equals(result.Status, "Succeeded", StringComparison.OrdinalIgnoreCase) &&
                            result.ExitCode == 0;

            run.BuildPassed = succeeded;
            AddResult(run, "Build Verification", succeeded, true, durationMs, succeeded
                ? $"Executor completed successfully using {result.Runner}."
                : $"Executor status: {result.Status}. {FirstLine(result.Stderr, result.Details)}");

            var testsPassed = false;
            var testDetails = "Not executed: the build did not succeed.";
            if (succeeded)
            {
                if (string.IsNullOrWhiteSpace(submission.ExpectedStdout))
                {
                    testDetails = "Not executed: no expected stdout was supplied, so no test verdict can be given.";
                }
                else
                {
                    testsPassed = string.Equals(
                        Normalize(result.Stdout),
                        Normalize(submission.ExpectedStdout),
                        StringComparison.Ordinal);
                    testDetails = testsPassed
                        ? "Executor stdout matched the supplied expected output."
                        : "Executor stdout did not match the supplied expected output.";
                }
            }

            run.TestsPassed = testsPassed;
            AddResult(run, "Unit & Integration Test Suite", testsPassed, true, durationMs, testDetails);
            AddResult(run, "Static Analysis & SOLID Conformance", false, false, 0,
                "Not executed: no static analyzer is configured; this check is informational only.");

            run.Status = succeeded && testsPassed ? ReviewStatus.Completed : ReviewStatus.Failed;
            run.CompletedAt = DateTimeOffset.UtcNow;
            return run;
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Executor unavailable for submission {SubmissionId}", submission.ProjectSubmissionId);
            return MarkInfrastructureFailure(run, $"Executor error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Automated checks failed for submission {SubmissionId}", submission.ProjectSubmissionId);
            return MarkInfrastructureFailure(run, "Automated checks failed before a verdict could be produced.");
        }
    }

    private static AutomatedCheckRun MarkInfrastructureFailure(AutomatedCheckRun run, string details)
    {
        run.Status = ReviewStatus.Failed;
        run.BuildPassed = false;
        run.TestsPassed = false;
        run.CompletedAt = DateTimeOffset.UtcNow;
        AddResult(run, "Build Verification", false, true, 0, details);
        AddResult(run, "Unit & Integration Test Suite", false, true, 0, "Not executed after executor failure.");
        AddResult(run, "Static Analysis & SOLID Conformance", false, false, 0, "Not executed.");
        return run;
    }

    private static void AddResult(
        AutomatedCheckRun run,
        string name,
        bool passed,
        bool isCritical,
        int durationMs,
        string details) =>
        run.Results.Add(new AutomatedCheckResult
        {
            CheckName = name,
            Passed = passed,
            IsCritical = isCritical,
            DurationMs = durationMs,
            Details = details.Length <= 2000 ? details : details[..2000]
        });

    private static string Normalize(string? value) =>
        (value ?? string.Empty).Replace("\r\n", "\n").Trim();

    private static string FirstLine(string? primary, string? fallback)
    {
        var value = string.IsNullOrWhiteSpace(primary) ? fallback : primary;
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var line = value.Split('\n', 2)[0].Trim();
        return string.IsNullOrEmpty(line) ? string.Empty : $"Details: {line}";
    }
}
