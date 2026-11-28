using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Dtos;

public class AutomatedCheckRunUpdateDto
{
    public ReviewStatus Status { get; set; }
    public bool? BuildPassed { get; set; }
    public bool? TestsPassed { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}
