using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Exercises.GetMyAttempts;

public sealed record GetMyAttemptsQuery(long UserId, long ExerciseId) : IQuery<IReadOnlyList<ExerciseAttempt>>;

public sealed class GetMyAttemptsQueryHandler : IRequestHandler<GetMyAttemptsQuery, IReadOnlyList<ExerciseAttempt>>
{
    private readonly ITeachMeWrongExerciseService _service;

    public GetMyAttemptsQueryHandler(ITeachMeWrongExerciseService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<ExerciseAttempt>> Handle(GetMyAttemptsQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetUserAttemptsAsync(request.UserId, request.ExerciseId, cancellationToken);
    }
}
