using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class LessonMaterialCreateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    public long? UserId { get; set; }

    [Required, MaxLength(100000)]
    public string Content { get; set; } = string.Empty;
}
