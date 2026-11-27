using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class LearningProject
{
    public long LearningProjectId { get; set; }
    public long CourseModuleId { get; set; }
    public long? RubricId { get; set; }
    public int Order { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Specification { get; set; } = string.Empty;

    public string Constraints { get; set; } = string.Empty;
    public string ExpectedOutcome { get; set; } = string.Empty;
    public PublicationStatus Status { get; set; } = PublicationStatus.Draft;
    public CourseModule? CourseModule { get; set; }
    public Rubric? Rubric { get; set; }
    public ICollection<ProjectRequirement> Requirements { get; set; } = new List<ProjectRequirement>();
    public ICollection<ProjectSubmission> Submissions { get; set; } = new List<ProjectSubmission>();
}
