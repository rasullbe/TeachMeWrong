namespace TeachMeWrong.Api.DTOs.GetDto;

public class ExerciseAssessmentGetDto
{
    public long ExerciseAssessmentId { get; set; }
    public long ExerciseAttemptId { get; set; }
    public long? ExaminerPromptVersionId { get; set; }
    public decimal Score { get; set; }
    public bool Passed { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public DateTimeOffset AssessedAt { get; set; }
}
