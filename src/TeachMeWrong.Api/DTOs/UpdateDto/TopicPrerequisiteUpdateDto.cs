using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class TopicPrerequisiteUpdateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    [Range(1, long.MaxValue)]
    public long PrerequisiteTopicId { get; set; }
}
