namespace TeachMeWrong.Api.Dtos;

public class TopicPrerequisiteGetDto
{
    public long TopicPrerequisiteId { get; set; }
    public long TopicId { get; set; }
    public long PrerequisiteTopicId { get; set; }
}
