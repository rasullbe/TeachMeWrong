using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class TopicPrerequisiteCreateDto
{
    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }

    [Range(1, long.MaxValue)]
    public long PrerequisiteTopicId { get; set; }
}
