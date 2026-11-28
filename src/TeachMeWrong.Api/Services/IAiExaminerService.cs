using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IAiExaminerService
{
    Task<ExerciseAssessment> EvaluateAttemptAsync(long attemptId, string locale, CancellationToken cancellationToken = default);

    Task<ExerciseAssessment> EvaluateAttemptAsync(
        long attemptId,
        AiQuotaReservation? reservation,
        string locale,
        CancellationToken cancellationToken = default);
}
