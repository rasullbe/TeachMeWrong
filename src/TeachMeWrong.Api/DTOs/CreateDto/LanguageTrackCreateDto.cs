using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class LanguageTrackCreateDto
{
    public Languages Language { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
