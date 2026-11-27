using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class TopicGetDto
{
    public long TopicId { get; set; }
    public long CourseModuleId { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MasteryThreshold { get; set; }
    public int EstimatedMinutes { get; set; }
    public PublicationStatus Status { get; set; }
}
