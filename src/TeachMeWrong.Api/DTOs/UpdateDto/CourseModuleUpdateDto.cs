using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class CourseModuleUpdateDto
{
    [Range(1, long.MaxValue)]
    public long LanguageTrackId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
