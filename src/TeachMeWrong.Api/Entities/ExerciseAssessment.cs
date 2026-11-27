using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class ExerciseAssessment
{
    public long ExerciseAssessmentId { get; set; }
    public long ExerciseAttemptId { get; set; }
    public long? ExaminerPromptVersionId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }

    [Required]
    public string Feedback { get; set; } = string.Empty;

    public DateTimeOffset AssessedAt { get; set; }
    public ExerciseAttempt? ExerciseAttempt { get; set; }
    public AiPromptVersion? ExaminerPromptVersion { get; set; }
    public ICollection<AssessmentCriterionResult> CriterionResults { get; set; } = new List<AssessmentCriterionResult>();
    public ICollection<AssessmentFinding> Findings { get; set; } = new List<AssessmentFinding>();
}
