using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class AssessmentFindingGetDto
{
    public long AssessmentFindingId { get; set; }
    public long ExerciseAssessmentId { get; set; }
    public FindingSeverity Severity { get; set; }
    public bool IsConfirmed { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Evidence { get; set; }
}
