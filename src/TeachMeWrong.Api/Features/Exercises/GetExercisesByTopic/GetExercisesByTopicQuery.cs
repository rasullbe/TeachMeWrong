using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.Exercises.GetExercisesByTopic;

public sealed record GetExercisesByTopicQuery(long TopicId, string Locale) : IQuery<IReadOnlyList<Exercise>>;

public sealed class GetExercisesByTopicQueryHandler : IRequestHandler<GetExercisesByTopicQuery, IReadOnlyList<Exercise>>
{
    private readonly ITeachMeWrongExerciseService _service;

    public GetExercisesByTopicQueryHandler(ITeachMeWrongExerciseService service)
    {
        _service = service;
    }

    public async Task<IReadOnlyList<Exercise>> Handle(GetExercisesByTopicQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetExercisesByTopicAsync(request.TopicId, request.Locale, cancellationToken);
    }
}
