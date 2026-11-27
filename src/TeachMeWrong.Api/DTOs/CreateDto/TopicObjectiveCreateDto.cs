using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class TopicObjectiveCreateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ExpectedSkill { get; set; } = string.Empty;
}
