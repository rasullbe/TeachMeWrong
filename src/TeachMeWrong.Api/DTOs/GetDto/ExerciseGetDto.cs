using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class ExerciseGetDto
{
    public long ExerciseId { get; set; }
    public long TopicId { get; set; }
    public long? RubricId { get; set; }
    public int Order { get; set; }
    public ExerciseType Type { get; set; }
    public int Difficulty { get; set; }
    public decimal MaximumScore { get; set; }
    public bool IsPublished { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
}
