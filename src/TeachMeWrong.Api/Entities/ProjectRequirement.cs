using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class ProjectRequirement
{
    public long ProjectRequirementId { get; set; }
    public long LearningProjectId { get; set; }
    public int Order { get; set; }
    public bool IsCritical { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public LearningProject? LearningProject { get; set; }
}
