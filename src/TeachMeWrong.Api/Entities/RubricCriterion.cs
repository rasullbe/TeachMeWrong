using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class RubricCriterion
{
    public long RubricCriterionId { get; set; }
    public long RubricId { get; set; }
    public int Order { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1)]
    public decimal Weight { get; set; }

    [Range(0, 100)]
    public decimal MaxScore { get; set; }

    public bool IsCritical { get; set; }
    public Rubric? Rubric { get; set; }
}
