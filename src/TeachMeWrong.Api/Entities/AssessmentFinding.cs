using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class AssessmentFinding
{
    public long AssessmentFindingId { get; set; }
    public long ExerciseAssessmentId { get; set; }
    public FindingSeverity Severity { get; set; }
    public bool IsConfirmed { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? Evidence { get; set; }
    public ExerciseAssessment? ExerciseAssessment { get; set; }
}
