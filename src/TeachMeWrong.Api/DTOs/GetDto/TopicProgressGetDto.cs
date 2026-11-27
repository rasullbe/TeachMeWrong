using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class TopicProgressGetDto
{
    public long TopicProgressId { get; set; }
    public long UserId { get; set; }
    public long TopicId { get; set; }
    public LearningProgressStatus Status { get; set; }
    public decimal MasteryScore { get; set; }
    public int ReviewCount { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? LastActivityAt { get; set; }
    public DateTimeOffset? MasteredAt { get; set; }
}
