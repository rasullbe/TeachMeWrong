using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class AutomatedCheckRunGetDto
{
    public long AutomatedCheckRunId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public ReviewStatus Status { get; set; }
    public bool? BuildPassed { get; set; }
    public bool? TestsPassed { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}
