using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class TopicObjective
{
    public long TopicObjectiveId { get; set; }
    public long TopicId { get; set; }
    public int Order { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public string ExpectedSkill { get; set; } = string.Empty;
    public Topic? Topic { get; set; }
}
