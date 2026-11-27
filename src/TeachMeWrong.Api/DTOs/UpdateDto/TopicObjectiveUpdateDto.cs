using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class TopicObjectiveUpdateDto
{
    [Range(0, int.MaxValue)]
    public int Order { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ExpectedSkill { get; set; } = string.Empty;
}
