using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class ExerciseAttemptCreateDto
{
    [Range(1, long.MaxValue)]
    public long ExerciseId { get; set; }

    [Required, MaxLength(50000)]
    public string Response { get; set; } = string.Empty;
}
