using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Exercises.GetExerciseById;

public sealed record GetExerciseByIdQuery(long Id, string Locale) : IQuery<Exercise>;

public sealed class GetExerciseByIdQueryHandler : IRequestHandler<GetExerciseByIdQuery, Exercise>
{
    private readonly ITeachMeWrongExerciseService _service;

    public GetExerciseByIdQueryHandler(ITeachMeWrongExerciseService service)
    {
        _service = service;
    }

    public async Task<Exercise> Handle(GetExerciseByIdQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetExerciseByIdAsync(request.Id, request.Locale, cancellationToken);
    }
}
