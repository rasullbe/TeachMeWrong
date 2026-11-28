using Microsoft.Extensions.Logging.Abstractions;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AutomatedCheckerTests
{
    [Fact]
    public async Task NoRunnableCode_KeepsVerdictPendingAndDoesNotCallExecutor()
    {
        var executor = new RecordingCodeExecutionService();
        var checker = new AutomatedCodeChecker(executor, NullLogger<AutomatedCodeChecker>.Instance);
        var submission = new ProjectSubmission
        {
            ProjectSubmissionId = 42,
            UserId = 7,
            RepositoryUrl = "https://github.com/example/project"
        };

        var run = await checker.ExecuteChecksAsync(submission);

        Assert.Equal(ReviewStatus.Pending, run.Status);
        Assert.False(run.BuildPassed);
        Assert.False(run.TestsPassed);
        Assert.Equal(0, executor.CallCount);
        Assert.All(run.Results.Where(result => result.IsCritical), result => Assert.False(result.Passed));
        Assert.Contains(run.Results, result => result.Details?.Contains("no source code", StringComparison.OrdinalIgnoreCase) == true);
    }
}
