using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class LessonMaterialUpdateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    [Required, MaxLength(100000)]
    public string Content { get; set; } = string.Empty;

    public LessonMaterialStatus Status { get; set; }
}
