namespace TeachMeWrong.Api.DTOs.GetDto;

public class TopicObjectiveGetDto
{
    public long TopicObjectiveId { get; set; }
    public long TopicId { get; set; }
    public int Order { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ExpectedSkill { get; set; } = string.Empty;
}
