using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IAiTeacherService
{
    Task<LessonMaterial> GenerateLessonMaterialAsync(long topicId, long userId, string locale, CancellationToken cancellationToken = default);
    Task<string> ExplainConceptAdaptiveAsync(long topicId, string studentQuery, long userId, string locale, CancellationToken cancellationToken = default);
}
