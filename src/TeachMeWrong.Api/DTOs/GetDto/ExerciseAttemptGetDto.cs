using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class ExerciseAttemptGetDto
{
    public long ExerciseAttemptId { get; set; }
    public long ExerciseId { get; set; }
    public long UserId { get; set; }
    public int AttemptNumber { get; set; }
    public ExerciseAttemptStatus Status { get; set; }
    public string Response { get; set; } = string.Empty;
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
}
