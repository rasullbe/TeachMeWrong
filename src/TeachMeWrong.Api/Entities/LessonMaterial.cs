using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class LessonMaterial
{
    public long LessonMaterialId { get; set; }
    public long TopicId { get; set; }
    public long? UserId { get; set; }
    public long? TeacherPromptVersionId { get; set; }
    public string? Locale { get; set; }
    public int Version { get; set; } = 1;

    [Required]
    public string Title { get; set; } = string.Empty;
    public LessonMaterialStatus Status { get; set; } = LessonMaterialStatus.Draft;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
    public Topic? Topic { get; set; }
    public User? User { get; set; }
    public AiPromptVersion? TeacherPromptVersion { get; set; }
}
