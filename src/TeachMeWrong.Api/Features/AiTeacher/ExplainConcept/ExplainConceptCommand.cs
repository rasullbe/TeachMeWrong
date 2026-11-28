using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AiTeacher.ExplainConcept;

public sealed record ExplainConceptCommand(long TopicId, string Query, long UserId, string Locale) : ICommand<string>;

public sealed class ExplainConceptCommandHandler : IRequestHandler<ExplainConceptCommand, string>
{
    private readonly IAiTeacherService _service;

    public ExplainConceptCommandHandler(IAiTeacherService service)
    {
        _service = service;
    }

    public async Task<string> Handle(ExplainConceptCommand request, CancellationToken cancellationToken)
    {
        return await _service.ExplainConceptAdaptiveAsync(request.TopicId, request.Query, request.UserId, request.Locale, cancellationToken);
    }
}
