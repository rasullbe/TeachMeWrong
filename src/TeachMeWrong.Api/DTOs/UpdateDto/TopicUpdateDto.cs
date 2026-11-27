using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class TopicUpdateDto
{
    [Range(1, long.MaxValue)]
    public long CourseModuleId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100)]
    public decimal MasteryThreshold { get; set; }

    [Range(0, 10000)]
    public int EstimatedMinutes { get; set; }

    public PublicationStatus Status { get; set; }
}
