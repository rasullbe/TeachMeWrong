using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class Exercise
{
    public long ExerciseId { get; set; }
    public long TopicId { get; set; }
    public long? RubricId { get; set; }
    public int Order { get; set; }
    public ExerciseType Type { get; set; }
    public int Difficulty { get; set; } = 1;
    public decimal MaximumScore { get; set; } = 100;
    public bool IsPublished { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Prompt { get; set; } = string.Empty;

    public string? ReferenceAnswer { get; set; }
    public Topic? Topic { get; set; }
    public Rubric? Rubric { get; set; }
    public ICollection<ExerciseAttempt> Attempts { get; set; } = new List<ExerciseAttempt>();
}
