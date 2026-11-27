using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class LearningProjectCreateDto
{
    [Range(1, long.MaxValue)]
    public long CourseModuleId { get; set; }

    public long? RubricId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(10000)]
    public string Specification { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string Constraints { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string ExpectedOutcome { get; set; } = string.Empty;
}
