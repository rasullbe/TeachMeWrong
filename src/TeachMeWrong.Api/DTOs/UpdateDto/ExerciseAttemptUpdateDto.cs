using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class ExerciseAttemptUpdateDto
{
    [Required, MaxLength(50000)]
    public string Response { get; set; } = string.Empty;
}
