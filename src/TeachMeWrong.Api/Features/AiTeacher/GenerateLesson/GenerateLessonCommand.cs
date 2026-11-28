using MediatR;
using TeachMeWrong.Api.Cqrs;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Features.AiTeacher.GenerateLesson;

public sealed record GenerateLessonCommand(long TopicId, long UserId, string Locale) : ICommand<LessonMaterial>;

public sealed class GenerateLessonCommandHandler : IRequestHandler<GenerateLessonCommand, LessonMaterial>
{
    private readonly IAiTeacherService _service;

    public GenerateLessonCommandHandler(IAiTeacherService service)
    {
        _service = service;
    }

    public async Task<LessonMaterial> Handle(GenerateLessonCommand request, CancellationToken cancellationToken)
    {
        return await _service.GenerateLessonMaterialAsync(request.TopicId, request.UserId, request.Locale, cancellationToken);
    }
}
