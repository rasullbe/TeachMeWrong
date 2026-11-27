using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class LearningProjectGetDto
{
    public long LearningProjectId { get; set; }
    public long CourseModuleId { get; set; }
    public long? RubricId { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Specification { get; set; } = string.Empty;
    public string Constraints { get; set; } = string.Empty;
    public string ExpectedOutcome { get; set; } = string.Empty;
    public PublicationStatus Status { get; set; }
}
