namespace TeachMeWrong.Api.Entities;

public class TopicPrerequisite
{
    public long TopicPrerequisiteId { get; set; }
    public long TopicId { get; set; }
    public long PrerequisiteTopicId { get; set; }
    public Topic? Topic { get; set; }
    public Topic? PrerequisiteTopic { get; set; }
}
