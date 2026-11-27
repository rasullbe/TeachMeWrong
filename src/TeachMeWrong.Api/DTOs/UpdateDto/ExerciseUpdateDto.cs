using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ExerciseUpdateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    public long? RubricId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    public ExerciseType Type { get; set; }

    [Range(1, 10)]
    public int Difficulty { get; set; }

    [Range(0, 1000)]
    public decimal MaximumScore { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(10000)]
    public string Prompt { get; set; } = string.Empty;

    [MaxLength(10000)]
    public string? ReferenceAnswer { get; set; }

    public bool IsPublished { get; set; }
}
