namespace TeachMeWrong.Api.Entities;

public class ProjectSubmission
{
    public long ProjectSubmissionId { get; set; }
    public long LearningProjectId { get; set; }
    public long UserId { get; set; }
    public int SubmissionNumber { get; set; }
    public ProjectSubmissionStatus Status { get; set; } = ProjectSubmissionStatus.Submitted;
    public string? RepositoryUrl { get; set; }
    public string? ArchiveStorageKey { get; set; }
    public string? Language { get; set; }
    public string? SourceCode { get; set; }
    public string? TestStdin { get; set; }
    public string? ExpectedStdout { get; set; }
    public int TimeoutMs { get; set; } = 10_000;
    public DateTimeOffset SubmittedAt { get; set; }
    public LearningProject? LearningProject { get; set; }
    public User? User { get; set; }
    public ICollection<ProjectReview> Reviews { get; set; } = new List<ProjectReview>();
    public ICollection<AutomatedCheckRun> AutomatedCheckRuns { get; set; } = new List<AutomatedCheckRun>();
    public ICollection<FinalProjectEvaluation> FinalEvaluations { get; set; } = new List<FinalProjectEvaluation>();
}
