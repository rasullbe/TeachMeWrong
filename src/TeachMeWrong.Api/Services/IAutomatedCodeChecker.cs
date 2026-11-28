using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.Services;

public interface IAutomatedCodeChecker
{
    Task<AutomatedCheckRun> ExecuteChecksAsync(ProjectSubmission submission, CancellationToken cancellationToken = default);
}
