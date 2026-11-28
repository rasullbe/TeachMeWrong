namespace TeachMeWrong.Api.Entities;

public class AutomatedCheckRun
{
    public long AutomatedCheckRunId { get; set; }
    public long ProjectSubmissionId { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
    public bool? BuildPassed { get; set; }
    public bool? TestsPassed { get; set; }
    public long? CodeExecutionRunId { get; set; }
    public string? ExecutionLogStorageKey { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public ProjectSubmission? ProjectSubmission { get; set; }
    public ICollection<AutomatedCheckResult> Results { get; set; } = new List<AutomatedCheckResult>();
}
