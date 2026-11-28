using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Exercises.SubmitAttempt;

public sealed record SubmitAttemptCommand(long ExerciseId, long UserId, string StudentResponse, string Locale) : ICommand<ExerciseAttempt>;

public sealed class SubmitAttemptCommandHandler : IRequestHandler<SubmitAttemptCommand, ExerciseAttempt>
{
    private readonly ITeachMeWrongExerciseService _service;

    public SubmitAttemptCommandHandler(ITeachMeWrongExerciseService service)
    {
        _service = service;
    }

    public async Task<ExerciseAttempt> Handle(SubmitAttemptCommand request, CancellationToken cancellationToken)
    {
        return await _service.SubmitAttemptAsync(request.ExerciseId, request.UserId, request.StudentResponse, request.Locale, cancellationToken);
    }
}
