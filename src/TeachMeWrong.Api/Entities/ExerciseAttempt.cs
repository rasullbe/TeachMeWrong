using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class ExerciseAttempt
{
    public long ExerciseAttemptId { get; set; }
    public long ExerciseId { get; set; }
    public long UserId { get; set; }
    public int AttemptNumber { get; set; }
    public ExerciseAttemptStatus Status { get; set; } = ExerciseAttemptStatus.InProgress;

    [Required]
    public string Response { get; set; } = string.Empty;

    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public Exercise? Exercise { get; set; }
    public User? User { get; set; }
    public ICollection<ExerciseAssessment> Assessments { get; set; } = new List<ExerciseAssessment>();
}
