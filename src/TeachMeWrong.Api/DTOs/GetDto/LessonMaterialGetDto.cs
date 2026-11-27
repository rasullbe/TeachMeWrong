using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class LessonMaterialGetDto
{
    public long LessonMaterialId { get; set; }
    public long TopicId { get; set; }
    public long? UserId { get; set; }
    public int Version { get; set; }
    public LessonMaterialStatus Status { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
