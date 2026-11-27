using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class TopicProgress
{
    public long TopicProgressId { get; set; }
    public long UserId { get; set; }
    public long TopicId { get; set; }
    public LearningProgressStatus Status { get; set; } = LearningProgressStatus.NotStarted;

    [Range(0, 100)]
    public decimal MasteryScore { get; set; }

    public int ReviewCount { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? LastActivityAt { get; set; }
    public DateTimeOffset? MasteredAt { get; set; }
    public User? User { get; set; }
    public Topic? Topic { get; set; }
}
