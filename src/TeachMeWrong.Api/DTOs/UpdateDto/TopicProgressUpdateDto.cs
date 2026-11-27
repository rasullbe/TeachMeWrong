using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class TopicProgressUpdateDto
{
    public LearningProgressStatus Status { get; set; }

    [Range(0, 100)]
    public decimal MasteryScore { get; set; }

    [Range(0, int.MaxValue)]
    public int ReviewCount { get; set; }

    public DateTimeOffset? LastActivityAt { get; set; }
    public DateTimeOffset? MasteredAt { get; set; }
}
