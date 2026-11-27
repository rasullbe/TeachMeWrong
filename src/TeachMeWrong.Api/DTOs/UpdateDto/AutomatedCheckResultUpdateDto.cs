using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AutomatedCheckResultUpdateDto
{
    public bool Passed { get; set; }
    public bool IsCritical { get; set; }

    [Required, MaxLength(200)]
    public string CheckName { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? Details { get; set; }
}
