using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class ProjectSubmissionGetDto
{
    public long ProjectSubmissionId { get; set; }
    public long LearningProjectId { get; set; }
    public long UserId { get; set; }
    public int SubmissionNumber { get; set; }
    public ProjectSubmissionStatus Status { get; set; }
    public string? RepositoryUrl { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
}
