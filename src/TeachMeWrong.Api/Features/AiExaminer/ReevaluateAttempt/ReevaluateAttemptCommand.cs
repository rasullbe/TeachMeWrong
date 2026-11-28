using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AiExaminer.ReevaluateAttempt;

public sealed record ReevaluateAttemptCommand(long AttemptId, string Locale) : ICommand<ExerciseAssessment>;

public sealed class ReevaluateAttemptCommandHandler : IRequestHandler<ReevaluateAttemptCommand, ExerciseAssessment>
{
    private readonly IAiExaminerService _service;

    public ReevaluateAttemptCommandHandler(IAiExaminerService service)
    {
        _service = service;
    }

    public async Task<ExerciseAssessment> Handle(ReevaluateAttemptCommand request, CancellationToken cancellationToken)
    {
        return await _service.EvaluateAttemptAsync(request.AttemptId, request.Locale, cancellationToken);
    }
}
