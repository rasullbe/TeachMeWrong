using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IProjectEvaluationPipeline
{
    Task<FinalProjectEvaluation> EvaluateSubmissionAsync(long submissionId, CancellationToken cancellationToken = default);
}
