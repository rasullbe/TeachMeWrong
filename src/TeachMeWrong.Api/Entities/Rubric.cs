using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class Rubric
{
    public long RubricId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public AssessmentTargetType TargetType { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public ICollection<RubricCriterion> Criteria { get; set; } = new List<RubricCriterion>();
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    public ICollection<LearningProject> Projects { get; set; } = new List<LearningProject>();
}
